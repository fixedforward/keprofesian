using System.Net;
using System.Net.Http.Json;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Profiles;

namespace ProfesiJemaat.Api.IntegrationTests.Profiles;

public class ProfilesEndpointTests : IntegrationTest
{
    [Fact]
    public async Task Search_NoFilter_ReturnsActiveProfilesSortedByName()
    {
        await SeedAsync(
            TestData.Profile("budi Santoso", "6281200000002"),
            TestData.Profile("Citra Dewi", "6281200000003"),
            TestData.Profile("Andi Wijaya", "6281200000001"));

        var cards = await SearchAsync("/api/profiles");

        Assert.Equal(["Andi Wijaya", "budi Santoso", "Citra Dewi"], cards.Select(card => card.Name));
    }

    [Theory]
    [InlineData("SANTOSO")]
    [InlineData("pt fake")]
    [InlineData("INSINYUR")]
    [InlineData("pondok")]
    [InlineData("BadMinton")]
    [InlineData("sertifikat k3")]
    [InlineData("konstruksi")]
    public async Task Search_Query_MatchesAnySearchFieldIgnoringCase(string query)
    {
        await SeedAsync(
            TestData.Profile(
                "Budi Santoso",
                "6281200000001",
                businessField: "Konstruksi",
                company: "PT Fake Maju",
                jobTitle: "Insinyur Sipil",
                address: "Pondok Fake 3",
                hobby: "Badminton",
                certification: "Sertifikat K3"),
            TestData.Profile("Citra Dewi", "6281200000002", company: "CV Lain", jobTitle: "Guru"));

        var cards = await SearchAsync($"/api/profiles?q={Uri.EscapeDataString(query)}");

        Assert.Equal("Budi Santoso", Assert.Single(cards).Name);
    }

    [Fact]
    public async Task Search_Category_ReturnsOnlyThatCategory()
    {
        await SeedAsync(
            TestData.Profile("Andi Wijaya", "6281200000001", businessField: "Kuliner"),
            TestData.Profile("Budi Santoso", "6281200000002", businessField: "Pendidikan"));

        var cards = await SearchAsync("/api/profiles?category=Pendidikan");

        Assert.Equal("Budi Santoso", Assert.Single(cards).Name);
    }

    [Theory]
    [InlineData(ProfileStatus.Removed)]
    [InlineData(ProfileStatus.Pending)]
    public async Task Search_ProfileNotActive_IsNotReturned(ProfileStatus status)
    {
        await SeedAsync(
            TestData.Profile("Andi Wijaya", "6281200000001"),
            TestData.Profile("Budi Santoso", "6281200000002", status: status));

        var cards = await SearchAsync("/api/profiles?q=budi");

        Assert.Empty(cards);
    }

    [Fact]
    public async Task Search_Phone_IsShownWithPlus()
    {
        await SeedAsync(TestData.Profile(TestData.MemberName, TestData.MemberPhone));

        var cards = await SearchAsync("/api/profiles");

        Assert.Equal("+6281211112222", Assert.Single(cards).Phone);
    }

    [Fact]
    public async Task Categories_ReturnsFixedList()
    {
        var response = await Client.GetAsync("/api/categories");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var categories = await response.Content.ReadFromJsonAsync<List<string>>();
        Assert.Equal(Categories.All, categories);
    }

    private async Task SeedAsync(params Profile[] profiles) =>
        await Factory.SeedAsync(db =>
        {
            db.Profiles.AddRange(profiles);
            return Task.CompletedTask;
        });

    private async Task<List<ProfileCard>> SearchAsync(string url)
    {
        var response = await Client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var cards = await response.Content.ReadFromJsonAsync<List<ProfileCard>>();
        return cards!;
    }
}
