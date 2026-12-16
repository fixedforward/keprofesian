namespace ProfesiJemaat.Services.Profiles;

public sealed record ProfileCard(
    int Id,
    string Name,
    string? Company,
    string BusinessField,
    string? JobTitle,
    string? Address,
    string Phone,
    string Email,
    string? Hobby,
    string? Certification,
    IReadOnlyList<ProfileLinkCard> Links);
