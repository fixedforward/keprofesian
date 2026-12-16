using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, admin.Id.ToString()), new Claim(ClaimTypes.Email, admin.Email)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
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

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new AdminMeResponse(User.FindFirstValue(ClaimTypes.Email) ?? string.Empty));
}
