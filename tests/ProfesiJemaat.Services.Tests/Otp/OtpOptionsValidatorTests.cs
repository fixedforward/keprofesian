using Microsoft.Extensions.Options;
using ProfesiJemaat.Services.Otp;
using ProfesiJemaat.Services.Otp.Email;

namespace ProfesiJemaat.Services.Tests.Otp;

public class OtpOptionsValidatorTests
{
    [Fact]
    public void Validate_EmailWithResendSettings_Succeeds()
    {
        var result = Validate(new OtpOptions { Channel = OtpChannel.Email });

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_Sms_FailsBecauseNotBuiltYet()
    {
        var result = Validate(new OtpOptions { Channel = OtpChannel.Sms });

        Assert.True(result.Failed);
        Assert.Contains("Sms is not implemented yet", result.FailureMessage);
    }

    [Fact]
    public void Validate_NoChannel_Fails()
    {
        var result = Validate(new OtpOptions());

        Assert.Contains("Set Otp:Channel", result.FailureMessage);
    }

    [Fact]
    public void Validate_EmailWithoutResendSettings_ListsBothMissingSettings()
    {
        var result = Validate(new OtpOptions { Channel = OtpChannel.Email }, new ResendOptions());

        Assert.Contains("Resend:ApiKey", result.FailureMessage);
        Assert.Contains("Resend:From", result.FailureMessage);
    }

    [Theory]
    [InlineData(3)]
    [InlineData(10)]
    public void Validate_CodeLengthOutOfRange_Fails(int codeLength)
    {
        var result = Validate(new OtpOptions { Channel = OtpChannel.Email, CodeLength = codeLength });

        Assert.Contains("Otp:CodeLength", result.FailureMessage);
    }

    private static ValidateOptionsResult Validate(OtpOptions options, ResendOptions? resend = null)
    {
        resend ??= new ResendOptions { ApiKey = "re_test", From = "noreply@example.test" };
        return new OtpOptionsValidator(Options.Create(resend)).Validate(null, options);
    }
}
