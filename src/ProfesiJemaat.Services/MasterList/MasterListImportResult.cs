using ProfesiJemaat.Core.MasterList;

namespace ProfesiJemaat.Services.MasterList;

public sealed record MasterListImportResult(
    int Added,
    int Updated,
    int Deactivated,
    IReadOnlyList<MasterListRowError> Errors);
