using System.Collections.Concurrent;
using ProfesiJemaat.Services.Otp;

namespace ProfesiJemaat.Api.IntegrationTests.Infrastructure;

public sealed class FakeOtpSender : IOtpSender
{
    private readonly ConcurrentQueue<(OtpRecipient Recipient, string Code)> _sent = new();

    public IReadOnlyList<(OtpRecipient Recipient, string Code)> Sent => _sent.ToList();

    public string LastCodeFor(string email) =>
        Sent.Last(message => message.Recipient.Email == email).Code;

    public Task SendAsync(OtpRecipient recipient, string code, CancellationToken cancellationToken)
    {
        _sent.Enqueue((recipient, code));
        return Task.CompletedTask;
    }
}
