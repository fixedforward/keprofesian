using ProfesiJemaat.Services.Otp;
using ProfesiJemaat.Services.Otp.Email;

namespace ProfesiJemaat.Services.Tests.Otp;

public class OtpEmailTemplateTests
{
    [Theory]
    [InlineData(OtpLanguage.Id, "Kode ini berlaku 10 menit.")]
    [InlineData(OtpLanguage.En, "The code is valid for 10 minutes.")]
    public void Html_ShowsCodeAndValidityInLanguage(OtpLanguage language, string validity)
    {
        var html = OtpEmailTemplate.Html("Fake Person", "123456", TimeSpan.FromMinutes(10), language);

        Assert.Contains("123456", html);
        Assert.Contains(validity, html);
    }

    [Fact]
    public void Html_EncodesName()
    {
        var html = OtpEmailTemplate.Html("<script>x</script>", "123456", TimeSpan.FromMinutes(10), OtpLanguage.Id);

        Assert.DoesNotContain("<script>", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Theory]
    [InlineData(OtpLanguage.Id, "Kode masuk Profesi Jemaat: 123456")]
    [InlineData(OtpLanguage.En, "Profesi Jemaat login code: 123456")]
    public void Subject_ContainsCodeInLanguage(OtpLanguage language, string expected)
    {
        Assert.Equal(expected, OtpEmailTemplate.Subject("123456", language));
    }
}
