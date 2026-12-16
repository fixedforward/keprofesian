using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Registration;

namespace ProfesiJemaat.Api.IntegrationTests.Registration;

public class RegistrationsEndpointTests : IntegrationTest
{
    private static readonly RegistrationRequest ValidRequest = new(
        Name: TestData.MemberName,
        Phone: "081211112222",
        Email: "yakob@example.test",
        Company: "PT Fake Maju",
        BusinessField: "Jasa Keuangan",
        JobTitle: "Konsultan",
        Address: "Fake Street 1",
        Certification: null,
        Hobby: "Membaca",
        Links: [new RegistrationLinkRequest("Website", "https://example.test")],
        Consent: true);

    [Fact]
    public async Task Register_PhoneAndNameMatch_Returns201AndSavesActiveProfile()
    {
        var master = await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var profiles = await Factory.QueryAsync(db => db.Profiles.Include(p => p.Links).ToListAsync());
        var profile = Assert.Single(profiles);
        Assert.Equal(json.GetProperty("id").GetInt32(), profile.Id);
        Assert.Equal(master.Id, profile.MasterMemberId);
        Assert.Equal(ProfileStatus.Active, profile.Status);
        Assert.Equal(TestData.MemberName, profile.Name);
        Assert.Equal(TestData.MemberPhone, profile.PhoneNormalized);
        Assert.Equal("Jasa Keuangan", profile.BusinessField);
        Assert.Equal("PT Fake Maju", profile.Company);
        Assert.Equal("yakob@example.test", profile.Email);
        var link = Assert.Single(profile.Links);
        Assert.Equal(("Website", "https://example.test"), (link.Label, link.Url));
    }

    [Fact]
    public async Task Register_PhoneInOtherFormat_StillMatches()
    {
        await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { Phone = "+62 812-1111-2222" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Register_PhoneNotInMasterList_Returns422NoMasterMatch()
    {
        await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { Phone = "081299990000" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("no_master_match", await response.ReadProblemCodeAsync());
        await AssertNoProfileSavedAsync();
    }

    [Fact]
    public async Task Register_NameDoesNotMatch_Returns422NoMasterMatch()
    {
        await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { Name = "Budi Hartono" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("no_master_match", await response.ReadProblemCodeAsync());
        await AssertNoProfileSavedAsync();
    }

    [Fact]
    public async Task Register_MasterMemberInactive_Returns422NoMasterMatch()
    {
        await SeedMasterMemberAsync(isActive: false);

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("no_master_match", await response.ReadProblemCodeAsync());
        await AssertNoProfileSavedAsync();
    }

    [Fact]
    public async Task Register_InvalidPhone_Returns400InvalidPhone()
    {
        await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { Phone = "abc" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_phone", await response.ReadProblemCodeAsync());
        await AssertNoProfileSavedAsync();
    }

    [Fact]
    public async Task Register_NoConsent_Returns400()
    {
        await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { Consent = false });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertNoProfileSavedAsync();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    [InlineData("not-an-email")]
    public async Task Register_MissingOrInvalidEmail_Returns400(string? email)
    {
        await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { Email = email! });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertNoProfileSavedAsync();
    }

    [Fact]
    public async Task Register_UnknownCategory_Returns400()
    {
        await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { BusinessField = "Astronomi" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertNoProfileSavedAsync();
    }

    [Fact]
    public async Task Register_SameMemberTwice_Returns409AlreadyRegistered()
    {
        await SeedMasterMemberAsync();
        await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("already_registered", await response.ReadProblemCodeAsync());
        var profiles = await Factory.QueryAsync(db => db.Profiles.ToListAsync());
        Assert.Single(profiles);
    }

    [Fact]
    public async Task Register_AfterProfileRemoved_Returns201()
    {
        await Factory.SeedAsync(db =>
        {
            db.Profiles.Add(TestData.Profile(
                TestData.MemberName,
                TestData.MemberPhone,
                status: ProfileStatus.Removed));
            return Task.CompletedTask;
        });

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var profiles = await Factory.QueryAsync(db => db.Profiles.ToListAsync());
        Assert.Equal(2, profiles.Count);
        Assert.Single(profiles, p => p.Status == ProfileStatus.Active);
    }

    private async Task<MasterMember> SeedMasterMemberAsync(bool isActive = true)
    {
        var master = TestData.MasterMember(isActive: isActive);
        await Factory.SeedAsync(db =>
        {
            db.MasterMembers.Add(master);
            return Task.CompletedTask;
        });
        return master;
    }

    private async Task AssertNoProfileSavedAsync()
    {
        var profiles = await Factory.QueryAsync(db => db.Profiles.ToListAsync());
        Assert.Empty(profiles);
    }
}
