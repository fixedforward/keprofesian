using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Core.Otp;

namespace ProfesiJemaat.Core.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<MasterMember> MasterMembers => Set<MasterMember>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<ProfileLink> ProfileLinks => Set<ProfileLink>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<MasterListImport> MasterListImports => Set<MasterListImport>();
    public DbSet<OneTimeCode> OneTimeCodes => Set<OneTimeCode>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MasterMember>()
            .HasIndex(member => member.PhoneNormalized)
            .IsUnique();

        modelBuilder.Entity<AdminUser>()
            .HasIndex(admin => admin.Email)
            .IsUnique();

        modelBuilder.Entity<Profile>(profile =>
        {
            profile.Property(p => p.Status).HasConversion<string>();
            profile.HasOne(p => p.MasterMember)
                .WithMany()
                .HasForeignKey(p => p.MasterMemberId)
                .OnDelete(DeleteBehavior.Restrict);
            profile.HasMany(p => p.Links)
                .WithOne()
                .HasForeignKey(link => link.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OneTimeCode>(code =>
        {
            code.Property(c => c.Purpose).HasConversion<string>();
            code.HasOne(c => c.Profile)
                .WithMany()
                .HasForeignKey(c => c.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);
            code.HasIndex(c => new { c.ProfileId, c.Purpose, c.CreatedAt });
        });
    }
}
