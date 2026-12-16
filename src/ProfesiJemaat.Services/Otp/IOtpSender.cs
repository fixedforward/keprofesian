namespace ProfesiJemaat.Services.Otp;

public interface IOtpSender
{
    Task SendAsync(OtpRecipient recipient, string code, CancellationToken cancellationToken);
}
