using System.ComponentModel.DataAnnotations;
using ProfesiJemaat.Services.Otp;

namespace ProfesiJemaat.Services.Members;

public sealed record ChangeEmailCodeRequest(
    [Required, StringLength(200), EmailAddress] string NewEmail,
    OtpLanguage Language = OtpLanguage.Id);
