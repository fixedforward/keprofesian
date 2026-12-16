using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Otp;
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
    public async Task Register_PhoneAndNameMatch_Returns201SavesPendingProfileAndSendsCode()
    {
        var master = await SeedMasterMemberAsync();

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var profiles = await Factory.QueryAsync(db => db.Profiles.Include(p => p.Links).ToListAsync());
        var profile = Assert.Single(profiles);
        Assert.Equal(json.GetProperty("id").GetInt32(), profile.Id);
        Assert.Equal(master.Id, profile.MasterMemberId);
        Assert.Equal(ProfileStatus.Pending, profile.Status);
        Assert.Equal(TestData.MemberName, profile.Name);
        Assert.Equal(TestData.MemberPhone, profile.PhoneNormalized);
        Assert.Equal("Jasa Keuangan", profile.BusinessField);
        Assert.Equal("PT Fake Maju", profile.Company);
        Assert.Equal("yakob@example.test", profile.Email);
        var link = Assert.Single(profile.Links);
        Assert.Equal(("Website", "https://example.test"), (link.Label, link.Url));
        var (recipient, code) = Assert.Single(Factory.OtpSender.Sent);
        Assert.Equal("yakob@example.test", recipient.Email);
        Assert.Equal(OtpLanguage.Id, recipient.Language);
        Assert.Matches("^[0-9]{6}$", code);
    }

    [Fact]
    public async Task Register_InEnglish_SendsCodeInEnglish()
    {
        await SeedMasterMemberAsync();

        await Client.PostAsJsonAsync("/api/registrations", ValidRequest with { Language = OtpLanguage.En });

        Assert.Equal(OtpLanguage.En, Assert.Single(Factory.OtpSender.Sent).Recipient.Language);
    }

    [Fact]
    public async Task Register_AgainWhilePending_OverwritesPendingProfile()
    {
        var master = await SeedMasterMemberAsync();
        var pending = TestData.Profile(TestData.MemberName, TestData.MemberPhone, status: ProfileStatus.Pending);
        pending.MasterMember = master;
        await Factory.SeedAsync(db =>
        {
            db.Profiles.Attach(pending);
            return Task.CompletedTask;
        });

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var profile = Assert.Single(await Factory.QueryAsync(db => db.Profiles.ToListAsync()));
        Assert.Equal(pending.Id, profile.Id);
        Assert.Equal(ProfileStatus.Pending, profile.Status);
        Assert.Equal("yakob@example.test", profile.Email);
        Assert.Equal("PT Fake Maju", profile.Company);
    }

    [Fact]
    public async Task Register_AgainWithinAMinute_Returns429AndKeepsFirstDetails()
    {
        await SeedMasterMemberAsync();
        await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        var response = await Client.PostAsJsonAsync(
            "/api/registrations",
            ValidRequest with { Email = "other@example.test" });

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal("too_many_codes", await response.ReadProblemCodeAsync());
        var profile = Assert.Single(await Factory.QueryAsync(db => db.Profiles.ToListAsync()));
        Assert.Equal("yakob@example.test", profile.Email);
        Assert.Single(Factory.OtpSender.Sent);
    }

    [Fact]
    public async Task Verify_RightCode_Returns204ActivatesProfileAndLogsInAsMember()
    {
        await SeedMasterMemberAsync();
        var id = await RegisterAsync();

        var response = await VerifyAsync(id, Factory.OtpSender.LastCodeFor("yakob@example.test"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var profile = await Factory.QueryAsync(db => db.Profiles.SingleAsync(p => p.Id == id));
        Assert.Equal(ProfileStatus.Active, profile.Status);
        Assert.Equal(HttpStatusCode.Forbidden, (await Client.GetAsync("/api/admin/me")).StatusCode);
    }

    [Fact]
    public async Task Verify_SameCodeTwice_SecondReturns404()
    {
        await SeedMasterMemberAsync();
        var id = await RegisterAsync();
        var code = Factory.OtpSender.LastCodeFor("yakob@example.test");
        await VerifyAsync(id, code);

        var response = await VerifyAsync(id, code);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("registration_not_found", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task Verify_WrongCode_Returns400AndStaysPending()
    {
        await SeedMasterMemberAsync();
        var id = await RegisterAsync();

        var response = await VerifyAsync(id, WrongCode());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_code", await response.ReadProblemCodeAsync());
        var profile = await Factory.QueryAsync(db => db.Profiles.SingleAsync(p => p.Id == id));
        Assert.Equal(ProfileStatus.Pending, profile.Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.GetAsync("/api/admin/me")).StatusCode);
    }

    [Fact]
    public async Task Verify_RightCodeAfterFiveWrongCodes_Returns400CodeExpired()
    {
        await SeedMasterMemberAsync();
        var id = await RegisterAsync();
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await VerifyAsync(id, WrongCode());
        }

        var response = await VerifyAsync(id, Factory.OtpSender.LastCodeFor("yakob@example.test"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("code_expired", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task Verify_UnknownId_Returns404()
    {
        var response = await VerifyAsync(9999, "123456");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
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
    public async Task Register_AfterVerified_Returns409AlreadyRegistered()
    {
        await SeedMasterMemberAsync();
        var id = await RegisterAsync();
        await VerifyAsync(id, Factory.OtpSender.LastCodeFor("yakob@example.test"));

        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("already_registered", await response.ReadProblemCodeAsync());
        var profiles = await Factory.QueryAsync(db => db.Profiles.ToListAsync());
        Assert.Single(profiles);
    }

    [Fact]
    public async Task Register_AfterProfileRemoved_Returns201AndAddsPendingProfile()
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
        Assert.Single(profiles, p => p.Status == ProfileStatus.Pending);
    }

    private async Task<int> RegisterAsync()
    {
        var response = await Client.PostAsJsonAsync("/api/registrations", ValidRequest);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("id").GetInt32();
    }

    private Task<HttpResponseMessage> VerifyAsync(int id, string code) =>
        Client.PostAsJsonAsync($"/api/registrations/{id}/verify", new VerifyCodeRequest(code));

    private string WrongCode()
    {
        var code = Factory.OtpSender.LastCodeFor("yakob@example.test");
        return code == "000000" ? "111111" : "000000";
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
