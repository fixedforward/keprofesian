using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Services.Otp;
using ProfesiJemaat.Services.Registration;

namespace ProfesiJemaat.Api.Registration;

[ApiController]
[Route("api/registrations")]
public sealed class RegistrationsController(IRegistrationService registrationService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await registrationService.RegisterAsync(request, cancellationToken));

    [HttpPost("{id:int}/verify")]
    public async Task<IActionResult> VerifyAsync(int id, VerifyCodeRequest request, CancellationToken cancellationToken)
    {
        var member = await registrationService.VerifyAsync(id, request.Code, cancellationToken);
        await HttpContext.SignInAsMemberAsync(member.ProfileId, member.Email);
        return NoContent();
    }
}
