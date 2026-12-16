using ProfesiJemaat.Core.Data;

namespace ProfesiJemaat.Services.Admin;

public interface IAdminService
{
    Task<IReadOnlyList<AdminProfile>> GetProfilesAsync(CancellationToken cancellationToken);

    Task RemoveProfileAsync(int id, CancellationToken cancellationToken);

    Task<AdminUser> VerifyLoginAsync(LoginRequest request, CancellationToken cancellationToken);
}
