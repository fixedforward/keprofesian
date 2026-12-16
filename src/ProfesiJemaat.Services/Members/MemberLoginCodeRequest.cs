using System.ComponentModel.DataAnnotations;
using ProfesiJemaat.Services.Otp;

namespace ProfesiJemaat.Services.Members;

public sealed record MemberLoginCodeRequest(
    [Required, StringLength(200)] string Identifier,
    OtpLanguage Language = OtpLanguage.Id);
