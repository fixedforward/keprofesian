using System.Text.Json.Serialization;

namespace ProfesiJemaat.Core.MasterList;

public sealed record MasterListRowError(
    [property: JsonPropertyName("row")] int RowNumber,
    string Reason);
