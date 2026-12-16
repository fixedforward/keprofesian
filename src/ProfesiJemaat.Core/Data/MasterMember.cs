namespace ProfesiJemaat.Core.Data;

public sealed class MasterMember
{
    public int Id { get; set; }
    public string PhoneNormalized { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Sekpel { get; set; }
    public string? Age { get; set; }
    public string? Hobby { get; set; }
    public string? Address { get; set; }
    public string? Job { get; set; }
    public bool? HasBusiness { get; set; }
    public string? BusinessName { get; set; }
    public string? BusinessField { get; set; }
    public string? Skills { get; set; }
    public bool IsActive { get; set; }
    public DateTime UpdatedAt { get; set; }
}
