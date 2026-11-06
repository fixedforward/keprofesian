using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Api.Data;

namespace ProfesiJemaat.Api.Admin;

[ApiController]
[Authorize]
[Route("api/admin/profiles")]
public sealed class AdminProfilesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminProfile>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var profiles = await db.Profiles
            .AsNoTracking()
            .OrderByDescending(p => p.Id)
            .ToListAsync(cancellationToken);

        return Ok(profiles.Select(p => new AdminProfile(
            p.Id,
            p.Name,
            "+" + p.PhoneNormalized,
            p.Email,
            p.Company,
            p.BusinessField,
            p.JobTitle,
            p.Status,
            p.CreatedAt)).ToList());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RemoveAsync(int id, CancellationToken cancellationToken)
    {
        var profile = await db.Profiles.SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (profile is null)
        {
            return this.CodedProblem(StatusCodes.Status404NotFound, "profile_not_found", "Profile not found.");
        }

        profile.Status = ProfileStatus.Removed;
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
