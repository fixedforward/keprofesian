using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Admin;
using ProfesiJemaat.Api.Data;

namespace ProfesiJemaat.Api.UseCases.Admin;

public sealed class GetAdminProfilesUseCase(AppDbContext db)
{
    public async Task<IReadOnlyList<AdminProfile>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var profiles = await db.Profiles
            .AsNoTracking()
            .OrderByDescending(p => p.Id)
            .ToListAsync(cancellationToken);

        return profiles.Select(p => new AdminProfile(
            p.Id,
            p.Name,
            "+" + p.PhoneNormalized,
            p.Email,
            p.Company,
            p.BusinessField,
            p.JobTitle,
            p.Status,
            p.CreatedAt)).ToList();
    }
}
