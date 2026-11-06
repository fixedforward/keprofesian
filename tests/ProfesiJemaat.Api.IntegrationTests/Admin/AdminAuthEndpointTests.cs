using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ProfesiJemaat.Api.Admin;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;

namespace ProfesiJemaat.Api.IntegrationTests.Admin;

public class AdminAuthEndpointTests : IntegrationTest
{
    [Fact]
    public async Task Login_RightPassword_Returns204AndSetsCookie()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/admin/login",
            new LoginRequest(AppFactory.AdminEmail, AppFactory.AdminPassword));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/admin/login",
            new LoginRequest(AppFactory.AdminEmail, "not-the-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("invalid_credentials", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task Me_WithoutLogin_Returns401()
    {
        var response = await Client.GetAsync("/api/admin/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_AfterLogin_Returns200WithEmail()
    {
        await Factory.LoginAsAdminAsync(Client);

        var response = await Client.GetAsync("/api/admin/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(AppFactory.AdminEmail, json.GetProperty("email").GetString());
    }
}
