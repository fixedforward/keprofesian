using System.Text.Json.Serialization;

namespace ProfesiJemaat.Services.Otp;

[JsonConverter(typeof(JsonStringEnumConverter<OtpLanguage>))]
public enum OtpLanguage
{
    Id,
    En,
}
