using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Core.Data;

namespace ProfesiJemaat.Api.Admin;

public static class AdminSeeder
{
    public static async Task SeedAsync(
        AppDbContext db,
        IConfiguration configuration,
        IPasswordHasher<AdminUser> passwordHasher)
    {
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (await db.AdminUsers.AnyAsync())
        {
            return;
        }

        var admin = new AdminUser { Email = email.Trim() };
        admin.PasswordHash = passwordHasher.HashPassword(admin, password);
        db.AdminUsers.Add(admin);
        await db.SaveChangesAsync();
    }
}
