using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Data;

namespace ProfesiJemaat.Api.MasterList;

public sealed class MasterListImporter(AppDbContext db)
{
    public async Task<MasterListImportResult> ImportAsync(
        MasterListParseResult parsed,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            // A retry must not see entities tracked by a failed attempt.
            db.ChangeTracker.Clear();
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            var now = DateTime.UtcNow;
            var existing = await db.MasterMembers.ToDictionaryAsync(member => member.PhoneNormalized, cancellationToken);

            var added = 0;
            var updated = 0;
            foreach (var row in parsed.Rows)
            {
                if (existing.TryGetValue(row.PhoneNormalized, out var member))
                {
                    updated++;
                }
                else
                {
                    member = new MasterMember { PhoneNormalized = row.PhoneNormalized };
                    db.MasterMembers.Add(member);
                    added++;
                }

                Apply(member, row, now);
            }

            var phonesInFile = parsed.Rows.Select(row => row.PhoneNormalized).ToHashSet();
            var deactivated = 0;
            foreach (var member in existing.Values.Where(m => m.IsActive && !phonesInFile.Contains(m.PhoneNormalized)))
            {
                member.IsActive = false;
                member.UpdatedAt = now;
                deactivated++;
            }

            db.MasterListImports.Add(new MasterListImport
            {
                FileName = fileName,
                ImportedAt = now,
                Added = added,
                Updated = updated,
                Deactivated = deactivated,
                ErrorCount = parsed.Errors.Count,
            });

            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new MasterListImportResult(added, updated, deactivated, parsed.Errors);
        });
    }

    private static void Apply(MasterMember member, MasterListRow row, DateTime now)
    {
        member.FullName = row.FullName;
        member.Sekpel = row.Sekpel;
        member.Age = row.Age;
        member.Hobby = row.Hobby;
        member.Address = row.Address;
        member.Job = row.Job;
        member.HasBusiness = row.HasBusiness;
        member.BusinessName = row.BusinessName;
        member.BusinessField = row.BusinessField;
        member.Skills = row.Skills;
        member.IsActive = true;
        member.UpdatedAt = now;
    }
}
