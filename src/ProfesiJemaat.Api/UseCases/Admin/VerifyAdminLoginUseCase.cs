using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Admin;
using ProfesiJemaat.Api.Data;

namespace ProfesiJemaat.Api.UseCases.Admin;

public sealed class VerifyAdminLoginUseCase(AppDbContext db, IPasswordHasher<AdminUser> passwordHasher)
{
    public async Task<AdminUser> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var admin = await db.AdminUsers.SingleOrDefaultAsync(a => a.Email.ToLower() == email, cancellationToken);
        if (admin is null
            || passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            throw new UseCaseException(UseCaseErrorKind.Unauthorized, "invalid_credentials", "Email or password is wrong.");
        }

        return admin;
    }
}
