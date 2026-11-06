namespace ProfesiJemaat.Api.MasterList;

public sealed record MasterListImportResult(
    int Added,
    int Updated,
    int Deactivated,
    IReadOnlyList<MasterListRowError> Errors);
