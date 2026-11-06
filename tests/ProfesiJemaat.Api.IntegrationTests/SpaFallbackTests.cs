using System.Net;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;

namespace ProfesiJemaat.Api.IntegrationTests;

public class SpaFallbackTests : IntegrationTest
{
    [Theory]
    [InlineData("/api/does-not-exist")]
    [InlineData("/api/does-not-exist.js")]
    public async Task UnknownApiPath_Returns404(string path)
    {
        var response = await Client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MissingFile_Returns404InsteadOfIndexHtml()
    {
        var response = await Client.GetAsync("/assets/does-not-exist.js");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
