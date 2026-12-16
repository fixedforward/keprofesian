using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Core.Data;

namespace ProfesiJemaat.Api.IntegrationTests.Admin;

public class AdminProfilesEndpointTests : IntegrationTest
{
    [Fact]
    public async Task GetAll_AfterLogin_ReturnsAllProfilesWithStatus()
    {
        await SeedAsync(
            TestData.Profile("Andi Wijaya", "6281200000001"),
            TestData.Profile("Budi Santoso", "6281200000002", status: ProfileStatus.Removed),
            TestData.Profile("Citra Lestari", "6281200000003", status: ProfileStatus.Pending));
        await Factory.LoginAsAdminAsync(Client);

        var response = await Client.GetAsync("/api/admin/profiles");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var statusByName = json.EnumerateArray().ToDictionary(
            profile => profile.GetProperty("name").GetString()!,
            profile => profile.GetProperty("status").GetString());
        Assert.Equal(3, statusByName.Count);
        Assert.Equal("Active", statusByName["Andi Wijaya"]);
        Assert.Equal("Removed", statusByName["Budi Santoso"]);
        Assert.Equal("Pending", statusByName["Citra Lestari"]);
    }

    [Fact]
    public async Task Remove_ExistingProfile_Returns204AndSetsRemoved()
    {
        var profile = TestData.Profile("Andi Wijaya", "6281200000001");
        await SeedAsync(profile);
        await Factory.LoginAsAdminAsync(Client);

        var response = await Client.DeleteAsync($"/api/admin/profiles/{profile.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var saved = await Factory.QueryAsync(db => db.Profiles.SingleAsync(p => p.Id == profile.Id));
        Assert.Equal(ProfileStatus.Removed, saved.Status);
    }

    [Fact]
    public async Task Remove_UnknownId_Returns404()
    {
        await Factory.LoginAsAdminAsync(Client);

        var response = await Client.DeleteAsync("/api/admin/profiles/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_WithoutLogin_Returns401()
    {
        var profile = TestData.Profile("Andi Wijaya", "6281200000001");
        await SeedAsync(profile);

        var response = await Client.DeleteAsync($"/api/admin/profiles/{profile.Id}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var saved = await Factory.QueryAsync(db => db.Profiles.SingleAsync(p => p.Id == profile.Id));
        Assert.Equal(ProfileStatus.Active, saved.Status);
    }

    private async Task SeedAsync(params Profile[] profiles) =>
        await Factory.SeedAsync(db =>
        {
            db.Profiles.AddRange(profiles);
            return Task.CompletedTask;
        });
}
