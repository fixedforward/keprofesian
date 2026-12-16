namespace ProfesiJemaat.Core.MasterList;

public sealed record MasterListImportResult(
    int Added,
    int Updated,
    int Deactivated,
    IReadOnlyList<MasterListRowError> Errors);
