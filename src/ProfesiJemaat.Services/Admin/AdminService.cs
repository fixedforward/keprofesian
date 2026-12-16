using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Common.Errors;
using ProfesiJemaat.Core.Data;

namespace ProfesiJemaat.Services.Admin;

public sealed class AdminService(AppDbContext db, IPasswordHasher<AdminUser> passwordHasher) : IAdminService
{
    public async Task<IReadOnlyList<AdminProfile>> GetProfilesAsync(CancellationToken cancellationToken)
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

    public async Task RemoveProfileAsync(int id, CancellationToken cancellationToken)
    {
        var profile = await db.Profiles.SingleOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new ServiceException(ServiceErrorKind.NotFound, "profile_not_found", "Profile not found.");

        profile.Status = ProfileStatus.Removed;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<AdminUser> VerifyLoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var admin = await db.AdminUsers.SingleOrDefaultAsync(a => a.Email.ToLower() == email, cancellationToken);
        if (admin is null
            || passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            throw new ServiceException(ServiceErrorKind.Unauthorized, "invalid_credentials", "Email or password is wrong.");
        }

        return admin;
    }
}
