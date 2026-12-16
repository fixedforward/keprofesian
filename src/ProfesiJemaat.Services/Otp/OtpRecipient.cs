namespace ProfesiJemaat.Services.Otp;

public sealed record OtpRecipient(string Email, string PhoneNormalized, string Name, OtpLanguage Language);
