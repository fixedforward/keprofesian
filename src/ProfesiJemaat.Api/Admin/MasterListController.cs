using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.MasterList;
using ProfesiJemaat.Api.UseCases.MasterList;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Authorize]
[Route("api/admin/master-list")]
public sealed class MasterListController(ImportMasterListUseCase importMasterList) : ControllerBase
{
    private const int MaxFileBytes = 5 * 1024 * 1024;

    [HttpPost]
    [RequestSizeLimit(MaxFileBytes)]
    public async Task<ActionResult<MasterListImportResult>> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        return Ok(await importMasterList.ExecuteAsync(stream, Path.GetFileName(file.FileName), cancellationToken));
    }
}
