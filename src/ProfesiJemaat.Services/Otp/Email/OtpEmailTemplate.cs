using System.Net;

namespace ProfesiJemaat.Services.Otp.Email;

public static class OtpEmailTemplate
{
    public static string Subject(string code, OtpLanguage language) => language switch
    {
        OtpLanguage.En => $"Profesi Jemaat login code: {code}",
        _ => $"Kode masuk Profesi Jemaat: {code}",
    };

    public static string Html(string name, string code, TimeSpan lifetime, OtpLanguage language)
    {
        var safeName = WebUtility.HtmlEncode(name);
        var minutes = (int)lifetime.TotalMinutes;
        var (greeting, intro, validity, ignore) = language switch
        {
            OtpLanguage.En => (
                $"Hello {safeName},",
                "Your code for Profesi Jemaat is:",
                $"The code is valid for {minutes} minutes.",
                "Did you not ask for this code? Then you can ignore this email."),
            _ => (
                $"Halo {safeName},",
                "Kode kamu untuk Profesi Jemaat:",
                $"Kode ini berlaku {minutes} menit.",
                "Tidak meminta kode ini? Abaikan email ini."),
        };

        return $"""
            <p>{greeting}</p>
            <p>{intro}</p>
            <p style="font-size:32px;font-weight:bold;letter-spacing:6px">{code}</p>
            <p>{validity}</p>
            <p style="color:#6b7280">{ignore}</p>
            """;
    }
}
