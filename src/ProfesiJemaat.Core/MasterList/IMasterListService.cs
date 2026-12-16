namespace ProfesiJemaat.Core.MasterList;

public interface IMasterListService
{
    Task<MasterListImportResult> ImportAsync(Stream file, string fileName, CancellationToken cancellationToken);
}
