using Microsoft.Extensions.Options;
using Resend;

namespace ProfesiJemaat.Services.Otp.Email;

public sealed class EmailOtpSender(IResend resend, IOptions<ResendOptions> resendOptions, IOptions<OtpOptions> otpOptions)
    : IOtpSender
{
    public async Task SendAsync(OtpRecipient recipient, string code, CancellationToken cancellationToken)
    {
        var message = new EmailMessage
        {
            From = resendOptions.Value.From,
            Subject = OtpEmailTemplate.Subject(code, recipient.Language),
            HtmlBody = OtpEmailTemplate.Html(recipient.Name, code, otpOptions.Value.Lifetime, recipient.Language),
        };
        message.To.Add(recipient.Email);

        await resend.EmailSendAsync(message, cancellationToken);
    }
}
