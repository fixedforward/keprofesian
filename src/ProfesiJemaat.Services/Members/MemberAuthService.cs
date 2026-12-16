using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Common.Errors;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Core.Otp;
using ProfesiJemaat.Services.Otp;

namespace ProfesiJemaat.Services.Members;

public sealed class MemberAuthService(AppDbContext db, IOtpService otpService) : IMemberAuthService
{
    public async Task RequestCodeAsync(MemberLoginCodeRequest request, CancellationToken cancellationToken)
    {
        var profile = await FindByIdentifierAsync(request.Identifier, cancellationToken);
        await otpService.IssueAsync(profile, OtpPurpose.Login, request.Language, newEmail: null, cancellationToken);
    }

    public async Task<MemberIdentity> LoginAsync(MemberLoginRequest request, CancellationToken cancellationToken)
    {
        var profile = await FindByIdentifierAsync(request.Identifier, cancellationToken);
        await otpService.VerifyAsync(profile.Id, OtpPurpose.Login, request.Code, cancellationToken);
        return new MemberIdentity(profile.Id, profile.Email);
    }

    public Task<MemberSummary?> FindActiveAsync(int profileId, CancellationToken cancellationToken) =>
        db.Profiles
            .Where(p => p.Id == profileId && p.Status == ProfileStatus.Active)
            .Select(p => new MemberSummary(p.Id, p.Email, p.Name))
            .SingleOrDefaultAsync(cancellationToken);

    private async Task<Profile> FindByIdentifierAsync(string input, CancellationToken cancellationToken)
    {
        var identifier = LoginIdentifier.Parse(input);
        var active = db.Profiles.Where(p => p.Status == ProfileStatus.Active);
        var matches = identifier.Email is not null
            ? await active.Where(p => p.Email.ToLower() == identifier.Email).Take(2).ToListAsync(cancellationToken)
            : await active.Where(p => p.PhoneNormalized == identifier.PhoneNormalized).Take(2).ToListAsync(cancellationToken);

        return matches.Count switch
        {
            0 => throw new ServiceException(
                ServiceErrorKind.NotFound,
                "member_not_found",
                "No profile with this email address or phone number. Sign up first."),
            1 => matches[0],
            _ => throw new ServiceException(
                ServiceErrorKind.RuleViolation,
                "email_shared",
                "More than one member uses this email address. Log in with your phone number."),
        };
    }
}
