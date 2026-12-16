namespace ProfesiJemaat.Core.MasterList;

public sealed record MasterListRow(
    int RowNumber,
    string FullName,
    string PhoneNormalized,
    string? Sekpel,
    string? Age,
    string? Hobby,
    string? Address,
    string? Job,
    bool? HasBusiness,
    string? BusinessName,
    string? BusinessField,
    string? Skills);
