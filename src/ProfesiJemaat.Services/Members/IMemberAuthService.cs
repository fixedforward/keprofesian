namespace ProfesiJemaat.Services.Members;

public interface IMemberAuthService
{
    Task RequestCodeAsync(MemberLoginCodeRequest request, CancellationToken cancellationToken);

    Task<MemberIdentity> LoginAsync(MemberLoginRequest request, CancellationToken cancellationToken);

    Task<MemberSummary?> FindActiveAsync(int profileId, CancellationToken cancellationToken);
}
