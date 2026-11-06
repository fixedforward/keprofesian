using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Api.Data;

namespace ProfesiJemaat.Api.Profiles;

[ApiController]
[Route("api/profiles")]
public sealed class ProfilesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProfileCard>>> SearchAsync(
        string? q,
        string? category,
        CancellationToken cancellationToken)
    {
        var query = db.Profiles
            .AsNoTracking()
            .Include(p => p.Links)
            .Where(p => p.Status == ProfileStatus.Active);

        if (category.TrimToNull() is { } categoryFilter)
        {
            query = query.Where(p => p.BusinessField == categoryFilter);
        }

        if (q.TrimToNull()?.ToLowerInvariant() is { } term)
        {
            query = query.Where(p =>
                p.Name.ToLower().Contains(term)
                || p.BusinessField.ToLower().Contains(term)
                || (p.Company != null && p.Company.ToLower().Contains(term))
                || (p.JobTitle != null && p.JobTitle.ToLower().Contains(term))
                || (p.Address != null && p.Address.ToLower().Contains(term))
                || (p.Hobby != null && p.Hobby.ToLower().Contains(term))
                || (p.Certification != null && p.Certification.ToLower().Contains(term)));
        }

        var profiles = await query
            .OrderBy(p => p.Name.ToLower())
            .ThenBy(p => p.Id)
            .ToListAsync(cancellationToken);

        return Ok(profiles.Select(ToCard).ToList());
    }

    private static ProfileCard ToCard(Profile profile) => new(
        profile.Id,
        profile.Name,
        profile.Company,
        profile.BusinessField,
        profile.JobTitle,
        profile.Address,
        "+" + profile.PhoneNormalized,
        profile.Email,
        profile.Hobby,
        profile.Certification,
        profile.Links.OrderBy(link => link.Id).Select(link => new ProfileLinkCard(link.Label, link.Url)).ToList());
}
