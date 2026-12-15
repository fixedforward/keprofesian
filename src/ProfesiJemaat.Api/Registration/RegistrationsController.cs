using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.UseCases.Registration;

namespace ProfesiJemaat.Api.Registration;

[ApiController]
[Route("api/registrations")]
public sealed class RegistrationsController(RegisterMemberUseCase registerMember) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RegisterAsync(RegistrationRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await registerMember.ExecuteAsync(request, cancellationToken));
}
