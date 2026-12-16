namespace ProfesiJemaat.Core.Data;

public sealed class Profile
{
    public int Id { get; set; }
    public int MasterMemberId { get; set; }
    public MasterMember MasterMember { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string PhoneNormalized { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Company { get; set; }
    public string BusinessField { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
    public string? Address { get; set; }
    public string? Certification { get; set; }
    public string? Hobby { get; set; }
    public DateTime ConsentAt { get; set; }
    public ProfileStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ProfileLink> Links { get; set; } = [];
}
