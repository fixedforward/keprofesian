using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Services.Members;

namespace ProfesiJemaat.Api.Common;

[ApiController]
[Authorize]
[Route("api/me")]
public sealed class MeController(IMemberAuthService memberAuthService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MeResponse>> GetAsync(CancellationToken cancellationToken)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        if (User.IsInRole(AuthRoles.Admin))
        {
            return new MeResponse(AuthRoles.Admin, email, null);
        }

        var member = await memberAuthService.FindActiveAsync(User.GetUserId(), cancellationToken);
        if (member is null)
        {
            await HttpContext.SignOutAppAsync();
            return Unauthorized();
        }

        return new MeResponse(AuthRoles.Member, member.Email, member.Name);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync()
    {
        await HttpContext.SignOutAppAsync();
        return NoContent();
    }
}
