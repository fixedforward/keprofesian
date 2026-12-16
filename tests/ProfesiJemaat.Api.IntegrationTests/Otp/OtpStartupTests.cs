using Microsoft.Extensions.Options;
using ProfesiJemaat.Api.IntegrationTests.Infrastructure;

namespace ProfesiJemaat.Api.IntegrationTests.Otp;

public class OtpStartupTests
{
    [Theory]
    [InlineData("Otp:Channel", "Sms", "Sms is not implemented yet")]
    [InlineData("Otp:Channel", "", "Set Otp:Channel")]
    [InlineData("Resend:ApiKey", "", "set Resend:ApiKey")]
    [InlineData("Resend:From", "", "set Resend:From")]
    public void Startup_WithBadOtpSettings_Fails(string key, string value, string expectedMessage)
    {
        using var factory = new AppFactory(settings: new Dictionary<string, string?> { [key] = value });

        var exception = Assert.Throws<OptionsValidationException>(() => factory.CreateApiClient());

        Assert.Contains(expectedMessage, exception.Message);
    }

    [Fact]
    public void Startup_InDevelopmentWithoutResendKey_Fails()
    {
        using var factory = new AppFactory("Development", new Dictionary<string, string?> { ["Resend:ApiKey"] = "" });

        var exception = Assert.Throws<OptionsValidationException>(() => factory.CreateApiClient());

        Assert.Contains("set Resend:ApiKey", exception.Message);
    }
}
