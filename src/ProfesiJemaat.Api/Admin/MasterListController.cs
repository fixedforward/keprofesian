using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Core.MasterList;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Authorize]
[Route("api/admin/master-list")]
public sealed class MasterListController(IMasterListService masterListService) : ControllerBase
{
    private const int MaxFileBytes = 5 * 1024 * 1024;

    [HttpPost]
    [RequestSizeLimit(MaxFileBytes)]
    public async Task<ActionResult<MasterListImportResult>> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        return Ok(await masterListService.ImportAsync(stream, Path.GetFileName(file.FileName), cancellationToken));
    }
}
