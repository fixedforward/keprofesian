using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Common.Errors;
using ProfesiJemaat.Common.Names;
using ProfesiJemaat.Common.Phones;
using ProfesiJemaat.Common.Strings;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Core.Otp;
using ProfesiJemaat.Services.Members;
using ProfesiJemaat.Services.Otp;

namespace ProfesiJemaat.Services.Registration;

public sealed class RegistrationService(AppDbContext db, IOtpService otpService) : IRegistrationService
{
    public async Task<RegistrationResponse> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken)
    {
        if (!PhoneNumberNormalizer.TryNormalize(request.Phone, out var phone))
        {
            throw new ServiceException(ServiceErrorKind.InvalidInput, "invalid_phone", "The phone number is not valid.");
        }

        var master = await db.MasterMembers
            .SingleOrDefaultAsync(m => m.IsActive && m.PhoneNormalized == phone, cancellationToken);
        if (master is null || !NameMatcher.Matches(request.Name, master.FullName))
        {
            throw new ServiceException(
                ServiceErrorKind.RuleViolation,
                "no_master_match",
                "The phone number and name do not match the member list.");
        }

        await EnsureNotRegisteredAsync(master.Id, cancellationToken);

        var now = DateTime.UtcNow;
        var profile = await db.Profiles
            .Include(p => p.Links)
            .SingleOrDefaultAsync(p => p.MasterMemberId == master.Id && p.Status == ProfileStatus.Pending, cancellationToken);
        if (profile is null)
        {
            profile = new Profile { MasterMemberId = master.Id, Status = ProfileStatus.Pending };
            db.Profiles.Add(profile);
        }
        else
        {
            await otpService.EnsureCanIssueAsync(profile.Id, OtpPurpose.SignUp, cancellationToken);
        }

        profile.Name = request.Name.Trim();
        profile.PhoneNormalized = phone;
        profile.Email = request.Email.Trim();
        profile.Company = request.Company.TrimToNull();
        profile.BusinessField = request.BusinessField;
        profile.JobTitle = request.JobTitle.TrimToNull();
        profile.Address = request.Address.TrimToNull();
        profile.Certification = request.Certification.TrimToNull();
        profile.Hobby = request.Hobby.TrimToNull();
        profile.ConsentAt = now;
        profile.CreatedAt = now;
        profile.Links = (request.Links ?? [])
            .Select(link => new ProfileLink { Label = link.Label.Trim(), Url = link.Url.Trim() })
            .ToList();
        await db.SaveChangesAsync(cancellationToken);

        await otpService.IssueAsync(profile, OtpPurpose.SignUp, request.Language, newEmail: null, cancellationToken);
        return new RegistrationResponse(profile.Id);
    }

    public async Task<MemberIdentity> VerifyAsync(int profileId, string code, CancellationToken cancellationToken)
    {
        var profile = await db.Profiles
            .SingleOrDefaultAsync(p => p.Id == profileId && p.Status == ProfileStatus.Pending, cancellationToken)
            ?? throw new ServiceException(
                ServiceErrorKind.NotFound,
                "registration_not_found",
                "There is no sign-up waiting for a code. Sign up again.");

        await otpService.VerifyAsync(profileId, OtpPurpose.SignUp, code, cancellationToken);
        await EnsureNotRegisteredAsync(profile.MasterMemberId, cancellationToken);

        profile.Status = ProfileStatus.Active;
        await db.SaveChangesAsync(cancellationToken);
        return new MemberIdentity(profile.Id, profile.Email);
    }

    private async Task EnsureNotRegisteredAsync(int masterMemberId, CancellationToken cancellationToken)
    {
        var alreadyRegistered = await db.Profiles.AnyAsync(
            p => p.MasterMemberId == masterMemberId && p.Status == ProfileStatus.Active,
            cancellationToken);
        if (alreadyRegistered)
        {
            throw new ServiceException(
                ServiceErrorKind.Conflict,
                "already_registered",
                "This member is already registered.");
        }
    }
}
