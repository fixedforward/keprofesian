using System.Text.Json.Serialization;

namespace ProfesiJemaat.Api.MasterList;

public sealed record MasterListRowError(
    [property: JsonPropertyName("row")] int RowNumber,
    string Reason);
