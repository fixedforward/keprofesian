using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Services.Admin;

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
    public async Task DevLogin_InDevelopment_LogsInAsConfiguredAdmin()
    {
        using var factory = new AppFactory("Development");
        using var client = factory.CreateApiClient();

        var response = await client.PostAsync("/api/admin/dev-login", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var me = await client.GetFromJsonAsync<JsonElement>("/api/admin/me");
        Assert.Equal(AppFactory.AdminEmail, me.GetProperty("email").GetString());
    }

    [Fact]
    public async Task DevLogin_OutsideDevelopment_Returns404()
    {
        var response = await Client.PostAsync("/api/admin/dev-login", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.GetAsync("/api/admin/me")).StatusCode);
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

    [Fact]
    public async Task Login_BehindHttpsProxy_SetsSecureCookie()
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/admin/login")
        {
            Content = JsonContent.Create(new LoginRequest(AppFactory.AdminEmail, AppFactory.AdminPassword)),
        };
        request.Headers.Add("X-Forwarded-Proto", "https");

        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_StoresDataProtectionKeyInDatabase()
    {
        await Factory.LoginAsAdminAsync(Client);

        var keyCount = await Factory.QueryAsync(db => db.DataProtectionKeys.CountAsync());

        Assert.True(keyCount > 0);
    }
}
