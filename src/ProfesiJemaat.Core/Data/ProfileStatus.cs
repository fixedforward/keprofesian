using System.Text.Json.Serialization;

namespace ProfesiJemaat.Core.Data;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ProfileStatus
{
    Active,
    Removed,
    Pending,
}
