using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Services.Admin;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Route("api/admin")]
public sealed class AdminAuthController(IAdminService adminService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var admin = await adminService.VerifyLoginAsync(request, cancellationToken);
        await HttpContext.SignInAsAdminAsync(admin.Id, admin.Email);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("dev-login")]
    public async Task<IActionResult> DevLoginAsync(
        [FromServices] IWebHostEnvironment environment,
        [FromServices] IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!environment.IsDevelopment())
        {
            return NotFound();
        }

        var request = new LoginRequest(configuration["Admin:Email"] ?? string.Empty, configuration["Admin:Password"] ?? string.Empty);
        return await LoginAsync(request, cancellationToken);
    }

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync()
    {
        await HttpContext.SignOutAppAsync();
        return NoContent();
    }

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new AdminMeResponse(User.FindFirstValue(ClaimTypes.Email) ?? string.Empty));
}
