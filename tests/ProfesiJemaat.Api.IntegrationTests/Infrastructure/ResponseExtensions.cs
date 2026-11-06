using System.Net.Http.Json;
using System.Text.Json;

namespace ProfesiJemaat.Api.IntegrationTests.Infrastructure;

public static class ResponseExtensions
{
    public static async Task<string?> ReadProblemCodeAsync(this HttpResponseMessage response)
    {
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.TryGetProperty("code", out var code) ? code.GetString() : null;
    }
}
