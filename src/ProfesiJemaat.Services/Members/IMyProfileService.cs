namespace ProfesiJemaat.Services.Members;

public interface IMyProfileService
{
    Task<MyProfile> GetAsync(int profileId, CancellationToken cancellationToken);

    Task<MyProfile> UpdateAsync(int profileId, UpdateMyProfileRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(int profileId, CancellationToken cancellationToken);

    Task RequestEmailChangeAsync(int profileId, ChangeEmailCodeRequest request, CancellationToken cancellationToken);

    Task<MemberIdentity> ConfirmEmailChangeAsync(int profileId, string code, CancellationToken cancellationToken);
}
