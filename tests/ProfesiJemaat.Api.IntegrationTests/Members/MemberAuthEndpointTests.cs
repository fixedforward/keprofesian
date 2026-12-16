using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Members;

namespace ProfesiJemaat.Api.IntegrationTests.Members;

public class MemberAuthEndpointTests : IntegrationTest
{
    [Theory]
    [InlineData("FAKE@Example.test ")]
    [InlineData("0812-1111-2222")]
    public async Task RequestCode_KnownEmailOrPhone_SendsCodeToProfileEmail(string identifier)
    {
        await SeedProfilesAsync(TestData.Profile(TestData.MemberName, TestData.MemberPhone));

        var response = await RequestCodeAsync(identifier);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(TestData.MemberEmail, Assert.Single(Factory.OtpSender.Sent).Recipient.Email);
    }

    [Fact]
    public async Task RequestCode_Unknown_Returns404MemberNotFound()
    {
        var response = await RequestCodeAsync("nobody@example.test");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("member_not_found", await response.ReadProblemCodeAsync());
        Assert.Empty(Factory.OtpSender.Sent);
    }

    [Theory]
    [InlineData(ProfileStatus.Pending)]
    [InlineData(ProfileStatus.Removed)]
    public async Task RequestCode_ProfileNotActive_Returns404(ProfileStatus status)
    {
        await SeedProfilesAsync(TestData.Profile(TestData.MemberName, TestData.MemberPhone, status: status));

        var response = await RequestCodeAsync(TestData.MemberEmail);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RequestCode_EmailSharedByTwoMembers_Returns422EmailShared()
    {
        await SeedProfilesAsync(
            TestData.Profile("Andi Wijaya", "6281200000001"),
            TestData.Profile("Sari Wijaya", "6281200000002"));

        var response = await RequestCodeAsync(TestData.MemberEmail);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("email_shared", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task RequestCode_NotEmailOrPhone_Returns400InvalidIdentifier()
    {
        var response = await RequestCodeAsync("yakob");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_identifier", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task Login_RightCode_SetsPersistentCookieAndMeShowsMember()
    {
        await SeedProfilesAsync(TestData.Profile(TestData.MemberName, TestData.MemberPhone));
        await RequestCodeAsync(TestData.MemberEmail);

        var response = await Client.PostAsJsonAsync(
            "/api/members/login",
            new MemberLoginRequest(TestData.MemberEmail, Factory.OtpSender.LastCodeFor(TestData.MemberEmail)));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.Contains("expires=", cookie, StringComparison.OrdinalIgnoreCase);
        var me = await Client.GetFromJsonAsync<JsonElement>("/api/me");
        Assert.Equal("Member", me.GetProperty("role").GetString());
        Assert.Equal(TestData.MemberName, me.GetProperty("name").GetString());
        Assert.Equal(TestData.MemberEmail, me.GetProperty("email").GetString());
    }

    [Fact]
    public async Task Login_WrongCode_Returns400AndStaysLoggedOut()
    {
        await SeedProfilesAsync(TestData.Profile(TestData.MemberName, TestData.MemberPhone));
        await RequestCodeAsync(TestData.MemberEmail);
        var code = Factory.OtpSender.LastCodeFor(TestData.MemberEmail);

        var response = await Client.PostAsJsonAsync(
            "/api/members/login",
            new MemberLoginRequest(TestData.MemberEmail, code == "000000" ? "111111" : "000000"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_code", await response.ReadProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.GetAsync("/api/me")).StatusCode);
    }

    [Fact]
    public async Task Me_WithoutLogin_Returns401()
    {
        var response = await Client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_AsAdmin_ReturnsAdminRole()
    {
        await Factory.LoginAsAdminAsync(Client);

        var me = await Client.GetFromJsonAsync<JsonElement>("/api/me");

        Assert.Equal("Admin", me.GetProperty("role").GetString());
        Assert.Equal(AppFactory.AdminEmail, me.GetProperty("email").GetString());
    }

    [Fact]
    public async Task Me_ProfileRemovedAfterLogin_Returns401()
    {
        var profile = TestData.Profile(TestData.MemberName, TestData.MemberPhone);
        await SeedProfilesAsync(profile);
        await Factory.LoginAsMemberAsync(Client);
        await Factory.SeedAsync(async db =>
            await db.Profiles.Where(p => p.Id == profile.Id)
                .ExecuteUpdateAsync(set => set.SetProperty(p => p.Status, ProfileStatus.Removed)));

        var response = await Client.GetAsync("/api/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Logout_AfterLogin_EndsSession()
    {
        await SeedProfilesAsync(TestData.Profile(TestData.MemberName, TestData.MemberPhone));
        await Factory.LoginAsMemberAsync(Client);

        var response = await Client.PostAsync("/api/me/logout", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.GetAsync("/api/me")).StatusCode);
    }

    private Task<HttpResponseMessage> RequestCodeAsync(string identifier) =>
        Client.PostAsJsonAsync("/api/members/login/code", new MemberLoginCodeRequest(identifier));

    private async Task SeedProfilesAsync(params Profile[] profiles) =>
        await Factory.SeedAsync(db =>
        {
            db.Profiles.AddRange(profiles);
            return Task.CompletedTask;
        });
}
