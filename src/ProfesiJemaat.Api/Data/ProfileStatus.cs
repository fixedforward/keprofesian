using System.Text.Json.Serialization;

namespace ProfesiJemaat.Api.Data;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProfileStatus
{
    Active,
    Removed,
}
