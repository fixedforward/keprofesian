namespace ProfesiJemaat.Services.Otp.Sms;

public sealed class SmsOtpSender : IOtpSender
{
    public Task SendAsync(OtpRecipient recipient, string code, CancellationToken cancellationToken) =>
        throw new NotImplementedException("Sending a code by SMS is not built yet. OtpOptionsValidator blocks Otp:Channel Sms at startup.");
}
