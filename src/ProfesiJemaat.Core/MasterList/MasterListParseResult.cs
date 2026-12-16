namespace ProfesiJemaat.Core.MasterList;

public sealed record MasterListParseResult(
    IReadOnlyList<MasterListRow> Rows,
    IReadOnlyList<MasterListRowError> Errors);
