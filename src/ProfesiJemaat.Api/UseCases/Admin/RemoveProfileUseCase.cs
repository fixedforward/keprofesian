using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Data;

namespace ProfesiJemaat.Api.UseCases.Admin;

public sealed class RemoveProfileUseCase(AppDbContext db)
{
    public async Task ExecuteAsync(int id, CancellationToken cancellationToken)
    {
        var profile = await db.Profiles.SingleOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new UseCaseException(UseCaseErrorKind.NotFound, "profile_not_found", "Profile not found.");

        profile.Status = ProfileStatus.Removed;
        await db.SaveChangesAsync(cancellationToken);
    }
}
