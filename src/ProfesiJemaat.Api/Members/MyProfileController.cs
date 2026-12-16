using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Services.Members;
using ProfesiJemaat.Services.Otp;

namespace ProfesiJemaat.Api.Members;

[ApiController]
[Authorize(Policy = AuthPolicies.Member)]
[Route("api/me")]
public sealed class MyProfileController(IMyProfileService myProfileService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<MyProfile>> GetAsync(CancellationToken cancellationToken) =>
        await myProfileService.GetAsync(User.GetUserId(), cancellationToken);

    [HttpPut("profile")]
    public async Task<ActionResult<MyProfile>> UpdateAsync(UpdateMyProfileRequest request, CancellationToken cancellationToken) =>
        await myProfileService.UpdateAsync(User.GetUserId(), request, cancellationToken);

    [HttpDelete("profile")]
    public async Task<IActionResult> DeleteAsync(CancellationToken cancellationToken)
    {
        await myProfileService.DeleteAsync(User.GetUserId(), cancellationToken);
        await HttpContext.SignOutAppAsync();
        return NoContent();
    }

    [HttpPost("email/code")]
    public async Task<IActionResult> RequestEmailChangeAsync(ChangeEmailCodeRequest request, CancellationToken cancellationToken)
    {
        await myProfileService.RequestEmailChangeAsync(User.GetUserId(), request, cancellationToken);
        return NoContent();
    }

    [HttpPost("email")]
    public async Task<IActionResult> ConfirmEmailChangeAsync(VerifyCodeRequest request, CancellationToken cancellationToken)
    {
        var member = await myProfileService.ConfirmEmailChangeAsync(User.GetUserId(), request.Code, cancellationToken);
        await HttpContext.SignInAsMemberAsync(member.ProfileId, member.Email);
        return NoContent();
    }
}
