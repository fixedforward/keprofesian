using System.Net;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;

namespace ProfesiJemaat.Api.IntegrationTests.Admin;

public class AdminEndpointsAccessTests : IntegrationTest
{
    [Theory]
    [InlineData("GET", "/api/admin/me")]
    [InlineData("POST", "/api/admin/logout")]
    [InlineData("GET", "/api/admin/profiles")]
    [InlineData("DELETE", "/api/admin/profiles/1")]
    [InlineData("GET", "/api/admin/master-list/sample")]
    [InlineData("POST", "/api/admin/master-list")]
    public async Task AdminEndpoint_AsMember_Returns403(string method, string path)
    {
        await Factory.SeedAsync(db =>
        {
            db.Profiles.Add(TestData.Profile(TestData.MemberName, TestData.MemberPhone));
            return Task.CompletedTask;
        });
        await Factory.LoginAsMemberAsync(Client);

        using var request = new HttpRequestMessage(new HttpMethod(method), path);
        if (method == "POST")
        {
            request.Content = new MultipartFormDataContent();
        }

        var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
