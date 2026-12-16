namespace ProfesiJemaat.Services.MasterList;

public interface IMasterListService
{
    Task<MasterListImportResult> ImportAsync(Stream file, string fileName, CancellationToken cancellationToken);
}
