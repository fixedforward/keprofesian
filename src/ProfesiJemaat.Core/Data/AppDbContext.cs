using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProfesiJemaat.Core.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<MasterMember> MasterMembers => Set<MasterMember>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<ProfileLink> ProfileLinks => Set<ProfileLink>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<MasterListImport> MasterListImports => Set<MasterListImport>();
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
    }
}
