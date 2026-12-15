using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.UseCases.Admin;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Authorize]
[Route("api/admin/profiles")]
public sealed class AdminProfilesController(
    GetAdminProfilesUseCase getAdminProfiles,
    RemoveProfileUseCase removeProfile) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminProfile>>> GetAllAsync(CancellationToken cancellationToken) =>
        Ok(await getAdminProfiles.ExecuteAsync(cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RemoveAsync(int id, CancellationToken cancellationToken)
    {
        await removeProfile.ExecuteAsync(id, cancellationToken);
        return NoContent();
    }
}
