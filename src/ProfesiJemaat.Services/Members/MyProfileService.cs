using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Common.Errors;
using ProfesiJemaat.Common.Strings;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Core.Otp;
using ProfesiJemaat.Services.Otp;
using ProfesiJemaat.Services.Profiles;

namespace ProfesiJemaat.Services.Members;

public sealed class MyProfileService(AppDbContext db, IOtpService otpService) : IMyProfileService
{
    public async Task<MyProfile> GetAsync(int profileId, CancellationToken cancellationToken) =>
        ToMyProfile(await FindActiveAsync(profileId, cancellationToken));

    public async Task<MyProfile> UpdateAsync(int profileId, UpdateMyProfileRequest request, CancellationToken cancellationToken)
    {
        var profile = await FindActiveAsync(profileId, cancellationToken);
        profile.Company = request.Company.TrimToNull();
        profile.BusinessField = request.BusinessField;
        profile.JobTitle = request.JobTitle.TrimToNull();
        profile.Address = request.Address.TrimToNull();
        profile.Certification = request.Certification.TrimToNull();
        profile.Hobby = request.Hobby.TrimToNull();
        profile.Links = (request.Links ?? [])
            .Select(link => new ProfileLink { Label = link.Label.Trim(), Url = link.Url.Trim() })
            .ToList();
        await db.SaveChangesAsync(cancellationToken);
        return ToMyProfile(profile);
    }

    public async Task DeleteAsync(int profileId, CancellationToken cancellationToken)
    {
        var profile = await FindActiveAsync(profileId, cancellationToken);
        profile.Status = ProfileStatus.Removed;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RequestEmailChangeAsync(int profileId, ChangeEmailCodeRequest request, CancellationToken cancellationToken)
    {
        var profile = await FindActiveAsync(profileId, cancellationToken);
        await otpService.IssueAsync(profile, OtpPurpose.ChangeEmail, request.Language, request.NewEmail.Trim(), cancellationToken);
    }

    public async Task<MemberIdentity> ConfirmEmailChangeAsync(int profileId, string code, CancellationToken cancellationToken)
    {
        var profile = await FindActiveAsync(profileId, cancellationToken);
        var oneTimeCode = await otpService.VerifyAsync(profileId, OtpPurpose.ChangeEmail, code, cancellationToken);
        profile.Email = oneTimeCode.NewEmail!;
        await db.SaveChangesAsync(cancellationToken);
        return new MemberIdentity(profile.Id, profile.Email);
    }

    private async Task<Profile> FindActiveAsync(int profileId, CancellationToken cancellationToken) =>
        await db.Profiles
            .Include(p => p.Links)
            .SingleOrDefaultAsync(p => p.Id == profileId && p.Status == ProfileStatus.Active, cancellationToken)
        ?? throw new ServiceException(ServiceErrorKind.NotFound, "profile_not_found", "Profile not found.");

    private static MyProfile ToMyProfile(Profile profile) => new(
        profile.Name,
        "+" + profile.PhoneNormalized,
        profile.Email,
        profile.Company,
        profile.BusinessField,
        profile.JobTitle,
        profile.Address,
        profile.Certification,
        profile.Hobby,
        profile.Links.Select(link => new ProfileLinkCard(link.Label, link.Url)).ToList());
}
