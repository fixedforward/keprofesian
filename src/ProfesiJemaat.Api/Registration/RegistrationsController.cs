using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Services.Registration;

namespace ProfesiJemaat.Api.Registration;

[ApiController]
[Route("api/registrations")]
public sealed class RegistrationsController(IRegistrationService registrationService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await registrationService.RegisterAsync(request, cancellationToken));
}
