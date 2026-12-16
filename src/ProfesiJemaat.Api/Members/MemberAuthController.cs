using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Services.Members;

namespace ProfesiJemaat.Api.Members;

[ApiController]
[Route("api/members")]
public sealed class MemberAuthController(IMemberAuthService memberAuthService) : ControllerBase
{
    [HttpPost("login/code")]
    public async Task<IActionResult> RequestCodeAsync(MemberLoginCodeRequest request, CancellationToken cancellationToken)
    {
        await memberAuthService.RequestCodeAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(MemberLoginRequest request, CancellationToken cancellationToken)
    {
        var member = await memberAuthService.LoginAsync(request, cancellationToken);
        await HttpContext.SignInAsMemberAsync(member.ProfileId, member.Email);
        return NoContent();
    }
}
