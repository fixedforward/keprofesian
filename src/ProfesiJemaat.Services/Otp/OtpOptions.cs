namespace ProfesiJemaat.Services.Otp;

public sealed class OtpOptions
{
    public const string SectionName = "Otp";

    public OtpChannel? Channel { get; set; }
    public int CodeLength { get; set; } = 6;
    public TimeSpan Lifetime { get; set; } = TimeSpan.FromMinutes(10);
    public int MaxAttempts { get; set; } = 5;
    public TimeSpan ResendCooldown { get; set; } = TimeSpan.FromMinutes(1);
    public int MaxPerHour { get; set; } = 5;
}
