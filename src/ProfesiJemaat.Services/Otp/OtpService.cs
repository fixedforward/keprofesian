using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProfesiJemaat.Common.Errors;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Core.Otp;

namespace ProfesiJemaat.Services.Otp;

public sealed class OtpService(
    AppDbContext db,
    IOtpSender sender,
    IPasswordHasher<OneTimeCode> hasher,
    IOptions<OtpOptions> options,
    TimeProvider timeProvider) : IOtpService
{
    public async Task EnsureCanIssueAsync(int profileId, OtpPurpose purpose, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var sentLastHour = await db.OneTimeCodes
            .Where(c => c.ProfileId == profileId && c.Purpose == purpose && c.CreatedAt > now.AddHours(-1))
            .Select(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
        if (sentLastHour.Count >= settings.MaxPerHour || sentLastHour.Exists(sentAt => sentAt > now - settings.ResendCooldown))
        {
            throw new ServiceException(
                ServiceErrorKind.TooManyRequests,
                "too_many_codes",
                "A code was sent too recently. Wait a moment and try again.");
        }
    }

    public async Task IssueAsync(
        Profile profile,
        OtpPurpose purpose,
        OtpLanguage language,
        string? newEmail,
        CancellationToken cancellationToken)
    {
        await EnsureCanIssueAsync(profile.Id, purpose, cancellationToken);

        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var code = RandomNumberGenerator
            .GetInt32(0, (int)Math.Pow(10, settings.CodeLength))
            .ToString($"D{settings.CodeLength}");
        var oneTimeCode = new OneTimeCode
        {
            ProfileId = profile.Id,
            Purpose = purpose,
            NewEmail = newEmail,
            CreatedAt = now,
            ExpiresAt = now + settings.Lifetime,
        };
        oneTimeCode.CodeHash = hasher.HashPassword(oneTimeCode, code);
        db.OneTimeCodes.Add(oneTimeCode);
        await db.SaveChangesAsync(cancellationToken);

        var recipient = new OtpRecipient(newEmail ?? profile.Email, profile.PhoneNormalized, profile.Name, language);
        await sender.SendAsync(recipient, code, cancellationToken);
    }

    public async Task<OneTimeCode> VerifyAsync(
        int profileId,
        OtpPurpose purpose,
        string code,
        CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var latest = await db.OneTimeCodes
            .Where(c => c.ProfileId == profileId && c.Purpose == purpose)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
        if (latest is null || latest.UsedAt is not null)
        {
            throw InvalidCode();
        }

        if (latest.ExpiresAt <= now || latest.Attempts >= settings.MaxAttempts)
        {
            throw new ServiceException(
                ServiceErrorKind.InvalidInput,
                "code_expired",
                "The code has expired. Ask for a new code.");
        }

        var result = hasher.VerifyHashedPassword(latest, latest.CodeHash, code.Trim());
        if (result == PasswordVerificationResult.Failed)
        {
            latest.Attempts++;
            await db.SaveChangesAsync(cancellationToken);
            throw InvalidCode();
        }

        latest.UsedAt = now;
        await db.SaveChangesAsync(cancellationToken);
        return latest;
    }

    private static ServiceException InvalidCode() =>
        new(ServiceErrorKind.InvalidInput, "invalid_code", "The code is not right.");
}
