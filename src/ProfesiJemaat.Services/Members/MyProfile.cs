using ProfesiJemaat.Services.Profiles;

namespace ProfesiJemaat.Services.Members;

public sealed record MyProfile(
    string Name,
    string Phone,
    string Email,
    string? Company,
    string BusinessField,
    string? JobTitle,
    string? Address,
    string? Certification,
    string? Hobby,
    IReadOnlyList<ProfileLinkCard> Links);
