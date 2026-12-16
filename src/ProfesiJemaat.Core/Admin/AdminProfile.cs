using ProfesiJemaat.Core.Data;

namespace ProfesiJemaat.Core.Admin;

public sealed record AdminProfile(
    int Id,
    string Name,
    string Phone,
    string? Email,
    string? Company,
    string BusinessField,
    string? JobTitle,
    ProfileStatus Status,
    DateTime CreatedAt);
