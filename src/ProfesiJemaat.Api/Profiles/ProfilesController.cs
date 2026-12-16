using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Services.Profiles;

namespace ProfesiJemaat.Api.Profiles;

[ApiController]
[Route("api/profiles")]
public sealed class ProfilesController(IProfileService profileService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProfileCard>>> SearchAsync(
        string? q,
        string? category,
        CancellationToken cancellationToken) =>
        Ok(await profileService.SearchAsync(q, category, cancellationToken));
}
