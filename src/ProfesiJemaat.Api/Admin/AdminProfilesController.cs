using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Services.Admin;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Authorize(Policy = AuthPolicies.Admin)]
[Route("api/admin/profiles")]
public sealed class AdminProfilesController(IAdminService adminService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminProfile>>> GetAllAsync(CancellationToken cancellationToken) =>
        Ok(await adminService.GetProfilesAsync(cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RemoveAsync(int id, CancellationToken cancellationToken)
    {
        await adminService.RemoveProfileAsync(id, cancellationToken);
        return NoContent();
    }
}
