using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.UseCases.Profiles;

namespace ProfesiJemaat.Api.Profiles;

[ApiController]
[Route("api/profiles")]
public sealed class ProfilesController(SearchProfilesUseCase searchProfiles) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProfileCard>>> SearchAsync(
        string? q,
        string? category,
        CancellationToken cancellationToken) =>
        Ok(await searchProfiles.ExecuteAsync(q, category, cancellationToken));
}
