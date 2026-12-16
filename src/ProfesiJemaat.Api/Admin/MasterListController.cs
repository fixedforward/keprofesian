using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Services.MasterList;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Authorize(Policy = AuthPolicies.Admin)]
[Route("api/admin/master-list")]
public sealed class MasterListController(IMasterListService masterListService) : ControllerBase
{
    private const int MaxFileBytes = 5 * 1024 * 1024;
    private const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    [HttpGet("sample")]
    public FileStreamResult DownloadSample() =>
        File(MasterListWorkbook.BuildSample(), XlsxContentType, "master-list-sample.xlsx");

    [HttpPost]
    [RequestSizeLimit(MaxFileBytes)]
    public async Task<ActionResult<MasterListImportResult>> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        return Ok(await masterListService.ImportAsync(stream, Path.GetFileName(file.FileName), cancellationToken));
    }
}
