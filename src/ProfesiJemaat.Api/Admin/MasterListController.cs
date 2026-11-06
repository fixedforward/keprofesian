using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Api.MasterList;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Authorize]
[Route("api/admin/master-list")]
public sealed class MasterListController(MasterListImporter importer) : ControllerBase
{
    private const int MaxFileBytes = 5 * 1024 * 1024;

    [HttpPost]
    [RequestSizeLimit(MaxFileBytes)]
    public async Task<IActionResult> UploadAsync(IFormFile file, CancellationToken cancellationToken)
    {
        MasterListParseResult parsed;
        await using (var stream = file.OpenReadStream())
        {
            try
            {
                parsed = MasterListParser.Parse(stream);
            }
            catch (MasterListFormatException exception)
            {
                return this.CodedProblem(StatusCodes.Status400BadRequest, "invalid_master_list", exception.Message);
            }
        }

        // An import deactivates every member missing from the file, so an empty file would deactivate everyone.
        if (parsed.Rows.Count == 0)
        {
            return this.CodedProblem(
                StatusCodes.Status400BadRequest,
                "invalid_master_list",
                "The file has no valid member rows.");
        }

        var result = await importer.ImportAsync(parsed, Path.GetFileName(file.FileName), cancellationToken);
        return Ok(result);
    }
}
