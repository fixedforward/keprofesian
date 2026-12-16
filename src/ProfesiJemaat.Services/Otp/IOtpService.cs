using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Core.Otp;

namespace ProfesiJemaat.Services.Otp;

public interface IOtpService
{
    Task EnsureCanIssueAsync(int profileId, OtpPurpose purpose, CancellationToken cancellationToken);

    Task IssueAsync(
        Profile profile,
        OtpPurpose purpose,
        OtpLanguage language,
        string? newEmail,
        CancellationToken cancellationToken);

    Task<OneTimeCode> VerifyAsync(int profileId, OtpPurpose purpose, string code, CancellationToken cancellationToken);
}
