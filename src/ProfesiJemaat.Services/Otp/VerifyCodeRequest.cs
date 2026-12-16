using System.ComponentModel.DataAnnotations;

namespace ProfesiJemaat.Services.Otp;

public sealed record VerifyCodeRequest([Required, StringLength(20)] string Code);
