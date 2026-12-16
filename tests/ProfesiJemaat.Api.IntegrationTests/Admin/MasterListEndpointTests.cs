using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;
using ProfesiJemaat.Services.MasterList;
using ProfesiJemaat.Services.Registration;

namespace ProfesiJemaat.Api.IntegrationTests.Admin;

public class MasterListEndpointTests : IntegrationTest
{
    private const string Phone1 = "081200000001";
    private const string Phone2 = "081200000002";
    private const string Phone3 = "081200000003";

    [Fact]
    public async Task Upload_NewFile_AddsAllRows()
    {
        await Factory.LoginAsAdminAsync(Client);
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", Phone1),
            MasterListWorkbook.Row("Fake Person Two", Phone2));

        var response = await UploadAsync(xlsx);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(2, json.GetProperty("added").GetInt32());
        Assert.Equal(0, json.GetProperty("updated").GetInt32());
        Assert.Equal(0, json.GetProperty("deactivated").GetInt32());
        Assert.Equal(0, json.GetProperty("errors").GetArrayLength());
        var members = await Factory.QueryAsync(db => db.MasterMembers.ToListAsync());
        Assert.Equal(2, members.Count);
        Assert.All(members, member => Assert.True(member.IsActive));
        var imports = await Factory.QueryAsync(db => db.MasterListImports.ToListAsync());
        var import = Assert.Single(imports);
        Assert.Equal("master.xlsx", import.FileName);
        Assert.Equal(2, import.Added);
    }

    [Fact]
    public async Task Upload_SecondFile_AddsUpdatesAndDeactivates()
    {
        await Factory.LoginAsAdminAsync(Client);
        using var fileA = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", Phone1),
            MasterListWorkbook.Row("Fake Person Two", Phone2, address: "Old Street 1"));
        using var fileB = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person Two", Phone2, address: "New Street 2"),
            MasterListWorkbook.Row("Fake Person Three", Phone3));
        await UploadAsync(fileA);

        var response = await UploadAsync(fileB);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, json.GetProperty("added").GetInt32());
        Assert.Equal(1, json.GetProperty("updated").GetInt32());
        Assert.Equal(1, json.GetProperty("deactivated").GetInt32());
        var members = await Factory.QueryAsync(db => db.MasterMembers.ToDictionaryAsync(m => m.PhoneNormalized));
        Assert.False(members["6281200000001"].IsActive);
        Assert.True(members["6281200000002"].IsActive);
        Assert.Equal("New Street 2", members["6281200000002"].Address);
        Assert.True(members["6281200000003"].IsActive);
    }

    [Fact]
    public async Task Upload_MemberBackInFile_CanSignUpAgain()
    {
        await Factory.LoginAsAdminAsync(Client);
        using var january = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", Phone1),
            MasterListWorkbook.Row("Fake Person Two", Phone2));
        using var february = MasterListWorkbook.Build(MasterListWorkbook.Row("Fake Person Two", Phone2));
        using var march = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", Phone1),
            MasterListWorkbook.Row("Fake Person Two", Phone2));
        await UploadAsync(january);
        await UploadAsync(february);
        var signUpWhileMissing = await SignUpPersonOneAsync();

        var response = await UploadAsync(march);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, signUpWhileMissing.StatusCode);
        Assert.Equal("no_master_match", await signUpWhileMissing.ReadProblemCodeAsync());
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(0, json.GetProperty("added").GetInt32());
        Assert.Equal(2, json.GetProperty("updated").GetInt32());
        Assert.Equal(0, json.GetProperty("deactivated").GetInt32());
        var member = await Factory.QueryAsync(db => db.MasterMembers.SingleAsync(m => m.PhoneNormalized == "6281200000001"));
        Assert.True(member.IsActive);
        Assert.Equal(HttpStatusCode.Created, (await SignUpPersonOneAsync()).StatusCode);
    }

    [Fact]
    public async Task Upload_FileWithBadRow_ImportsGoodRowsAndListsError()
    {
        await Factory.LoginAsAdminAsync(Client);
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", Phone1),
            MasterListWorkbook.Row("Fake Person Two", "abc"));

        var response = await UploadAsync(xlsx);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(1, json.GetProperty("added").GetInt32());
        var error = Assert.Single(json.GetProperty("errors").EnumerateArray());
        Assert.Equal(4, error.GetProperty("row").GetInt32());
        Assert.Equal("invalid_phone", error.GetProperty("reason").GetString());
        var members = await Factory.QueryAsync(db => db.MasterMembers.ToListAsync());
        Assert.Single(members);
        var imports = await Factory.QueryAsync(db => db.MasterListImports.ToListAsync());
        Assert.Equal(1, Assert.Single(imports).ErrorCount);
    }

    [Fact]
    public async Task Upload_NotAnXlsx_Returns400InvalidMasterList()
    {
        await Factory.LoginAsAdminAsync(Client);
        using var notAnXlsx = new MemoryStream(Encoding.UTF8.GetBytes("this is plain text, not a workbook"));

        var response = await UploadAsync(notAnXlsx);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_master_list", await response.ReadProblemCodeAsync());
        var members = await Factory.QueryAsync(db => db.MasterMembers.ToListAsync());
        Assert.Empty(members);
    }

    [Fact]
    public async Task Upload_NoValidRows_Returns400AndKeepsMembersActive()
    {
        await Factory.LoginAsAdminAsync(Client);
        using var fileA = MasterListWorkbook.Build(MasterListWorkbook.Row("Fake Person One", Phone1));
        using var onlyBadRows = MasterListWorkbook.Build(MasterListWorkbook.Row("Fake Person Two", "abc"));
        await UploadAsync(fileA);

        var response = await UploadAsync(onlyBadRows);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("invalid_master_list", await response.ReadProblemCodeAsync());
        var member = Assert.Single(await Factory.QueryAsync(db => db.MasterMembers.ToListAsync()));
        Assert.True(member.IsActive);
        var imports = await Factory.QueryAsync(db => db.MasterListImports.ToListAsync());
        Assert.Single(imports);
    }

    [Fact]
    public async Task Upload_WithoutLogin_Returns401()
    {
        using var xlsx = MasterListWorkbook.Build(MasterListWorkbook.Row("Fake Person One", Phone1));

        var response = await UploadAsync(xlsx);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var members = await Factory.QueryAsync(db => db.MasterMembers.ToListAsync());
        Assert.Empty(members);
    }

    [Fact]
    public async Task DownloadSample_AsAdmin_ReturnsXlsxThatImportsWithoutErrors()
    {
        await Factory.LoginAsAdminAsync(Client);

        var response = await Client.GetAsync("/api/admin/master-list/sample");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("master-list-sample.xlsx", response.Content.Headers.ContentDisposition?.FileNameStar);
        using var xlsx = new MemoryStream(await response.Content.ReadAsByteArrayAsync());
        var upload = await UploadAsync(xlsx);
        var json = await upload.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(10, json.GetProperty("added").GetInt32());
        Assert.Equal(0, json.GetProperty("errors").GetArrayLength());
    }

    [Fact]
    public async Task DownloadSample_WithoutLogin_Returns401()
    {
        var response = await Client.GetAsync("/api/admin/master-list/sample");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private Task<HttpResponseMessage> SignUpPersonOneAsync() =>
        Client.PostAsJsonAsync("/api/registrations", new RegistrationRequest(
            Name: "Fake Person One",
            Phone: Phone1,
            Email: "one@example.test",
            Company: null,
            BusinessField: "Jasa Keuangan",
            JobTitle: null,
            Address: null,
            Certification: null,
            Hobby: null,
            Links: null,
            Consent: true));

    private async Task<HttpResponseMessage> UploadAsync(Stream xlsx)
    {
        xlsx.Position = 0;
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(xlsx), "file", "master.xlsx");
        return await Client.PostAsync("/api/admin/master-list", content);
    }
}
