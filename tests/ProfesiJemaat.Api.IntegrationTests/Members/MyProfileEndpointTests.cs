using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Members;
using ProfesiJemaat.Services.Otp;
using ProfesiJemaat.Services.Registration;

namespace ProfesiJemaat.Api.IntegrationTests.Members;

public class MyProfileEndpointTests : IntegrationTest
{
    private const string NewEmail = "new@example.test";

    private static readonly UpdateMyProfileRequest ValidUpdate = new(
        Company: "PT Fake Baru",
        BusinessField: "Jasa Keuangan",
        JobTitle: "Direktur",
        Address: null,
        Certification: "CFA",
        Hobby: null,
        Links: [new RegistrationLinkRequest("LinkedIn", "https://linkedin.example.test/fake")]);

    private readonly Profile _profile = TestData.Profile(TestData.MemberName, TestData.MemberPhone, company: "PT Fake Lama");

    [Fact]
    public async Task Get_AsMember_ReturnsOwnProfile()
    {
        await LoginAsync();

        var json = await Client.GetFromJsonAsync<JsonElement>("/api/me/profile");

        Assert.Equal(TestData.MemberName, json.GetProperty("name").GetString());
        Assert.Equal("+" + TestData.MemberPhone, json.GetProperty("phone").GetString());
        Assert.Equal(TestData.MemberEmail, json.GetProperty("email").GetString());
        Assert.Equal("PT Fake Lama", json.GetProperty("company").GetString());
    }

    [Fact]
    public async Task Get_WithoutLogin_Returns401()
    {
        var response = await Client.GetAsync("/api/me/profile");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_AsAdmin_Returns403()
    {
        await Factory.LoginAsAdminAsync(Client);

        var response = await Client.GetAsync("/api/me/profile");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_FreeFields_SavesThemAndKeepsNamePhoneAndEmail()
    {
        await LoginAsync();

        var response = await Client.PutAsJsonAsync(
            "/api/me/profile",
            new { ValidUpdate.Company, ValidUpdate.BusinessField, ValidUpdate.JobTitle, ValidUpdate.Certification, ValidUpdate.Links, Name = "Someone Else", Email = NewEmail });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var saved = await Factory.QueryAsync(db => db.Profiles.Include(p => p.Links).SingleAsync(p => p.Id == _profile.Id));
        Assert.Equal("PT Fake Baru", saved.Company);
        Assert.Equal("Direktur", saved.JobTitle);
        Assert.Equal("CFA", saved.Certification);
        Assert.Equal("LinkedIn", Assert.Single(saved.Links).Label);
        Assert.Equal(TestData.MemberName, saved.Name);
        Assert.Equal(TestData.MemberPhone, saved.PhoneNormalized);
        Assert.Equal(TestData.MemberEmail, saved.Email);
    }

    [Fact]
    public async Task Update_UnknownCategory_Returns400()
    {
        await LoginAsync();

        var response = await Client.PutAsJsonAsync("/api/me/profile", ValidUpdate with { BusinessField = "Not a category" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Delete_SetsRemovedAndLogsOut()
    {
        await LoginAsync();

        var response = await Client.DeleteAsync("/api/me/profile");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var saved = await Factory.QueryAsync(db => db.Profiles.SingleAsync(p => p.Id == _profile.Id));
        Assert.Equal(ProfileStatus.Removed, saved.Status);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.GetAsync("/api/me")).StatusCode);
    }

    [Fact]
    public async Task ChangeEmail_RightCode_SendsCodeToNewAddressAndSavesIt()
    {
        await LoginAsync();

        var codeResponse = await Client.PostAsJsonAsync("/api/me/email/code", new ChangeEmailCodeRequest(NewEmail));
        var response = await Client.PostAsJsonAsync("/api/me/email", new VerifyCodeRequest(Factory.OtpSender.LastCodeFor(NewEmail)));

        Assert.Equal(HttpStatusCode.NoContent, codeResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var saved = await Factory.QueryAsync(db => db.Profiles.SingleAsync(p => p.Id == _profile.Id));
        Assert.Equal(NewEmail, saved.Email);
        var me = await Client.GetFromJsonAsync<JsonElement>("/api/me");
        Assert.Equal(NewEmail, me.GetProperty("email").GetString());
    }

    [Fact]
    public async Task ChangeEmail_WrongCode_KeepsOldEmail()
    {
        await LoginAsync();
        await Client.PostAsJsonAsync("/api/me/email/code", new ChangeEmailCodeRequest(NewEmail));
        var code = Factory.OtpSender.LastCodeFor(NewEmail);

        var response = await Client.PostAsJsonAsync("/api/me/email", new VerifyCodeRequest(code == "000000" ? "111111" : "000000"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var saved = await Factory.QueryAsync(db => db.Profiles.SingleAsync(p => p.Id == _profile.Id));
        Assert.Equal(TestData.MemberEmail, saved.Email);
    }

    [Fact]
    public async Task ChangeEmail_InvalidAddress_Returns400AndSendsNothing()
    {
        await LoginAsync();
        var sentBefore = Factory.OtpSender.Sent.Count;

        var response = await Client.PostAsJsonAsync("/api/me/email/code", new ChangeEmailCodeRequest("not-an-email"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(sentBefore, Factory.OtpSender.Sent.Count);
    }

    private async Task LoginAsync()
    {
        await Factory.SeedAsync(db =>
        {
            db.Profiles.Add(_profile);
            return Task.CompletedTask;
        });
        await Factory.LoginAsMemberAsync(Client);
    }
}
