using Microsoft.Extensions.Options;
using ProfesiJemaat.Services.Otp.Email;

namespace ProfesiJemaat.Services.Otp;

public sealed class OtpOptionsValidator(IOptions<ResendOptions> resendOptions) : IValidateOptions<OtpOptions>
{
    public ValidateOptionsResult Validate(string? name, OtpOptions options)
    {
        var errors = new List<string>();

        switch (options.Channel)
        {
            case null:
                errors.Add("Set Otp:Channel, e.g. Otp__Channel=Email.");
                break;
            case OtpChannel.Sms:
                errors.Add("Otp:Channel Sms is not implemented yet. Use Email.");
                break;
            case OtpChannel.Email:
                var resend = resendOptions.Value;
                if (string.IsNullOrWhiteSpace(resend.ApiKey))
                {
                    errors.Add("Otp:Channel is Email, so set Resend:ApiKey.");
                }

                if (string.IsNullOrWhiteSpace(resend.From))
                {
                    errors.Add("Otp:Channel is Email, so set Resend:From, e.g. \"Profesi Jemaat <noreply@example.com>\".");
                }

                break;
        }

        if (options.CodeLength is < 4 or > 9)
        {
            errors.Add("Otp:CodeLength must be between 4 and 9.");
        }

        if (options.Lifetime <= TimeSpan.Zero || options.MaxAttempts < 1 || options.MaxPerHour < 1)
        {
            errors.Add("Otp:Lifetime, Otp:MaxAttempts and Otp:MaxPerHour must be positive.");
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
