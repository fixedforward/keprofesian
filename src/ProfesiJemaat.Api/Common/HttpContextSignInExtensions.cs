using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ProfesiJemaat.Api.Common;

public static class HttpContextSignInExtensions
{
    public static Task SignInAsAdminAsync(this HttpContext httpContext, int adminId, string email) =>
        httpContext.SignInWithRoleAsync(AuthRoles.Admin, adminId, email, AuthRoles.AdminLifetime, isPersistent: false);

    public static Task SignInAsMemberAsync(this HttpContext httpContext, int profileId, string email) =>
        httpContext.SignInWithRoleAsync(AuthRoles.Member, profileId, email, AuthRoles.MemberLifetime, isPersistent: true);

    public static Task SignOutAppAsync(this HttpContext httpContext) =>
        httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    private static Task SignInWithRoleAsync(
        this HttpContext httpContext,
        string role,
        int id,
        string email,
        TimeSpan lifetime,
        bool isPersistent)
    {
        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role),
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);
        var properties = new AuthenticationProperties
        {
            IsPersistent = isPersistent,
            ExpiresUtc = DateTimeOffset.UtcNow.Add(lifetime),
        };
        return httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);
    }
}
