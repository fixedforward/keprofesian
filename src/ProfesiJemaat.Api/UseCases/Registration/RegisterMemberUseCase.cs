using Microsoft.EntityFrameworkCore;
using ProfesiJemaat.Api.Common;
using ProfesiJemaat.Api.Data;
using ProfesiJemaat.Api.Names;
using ProfesiJemaat.Api.Phones;
using ProfesiJemaat.Api.Registration;

namespace ProfesiJemaat.Api.UseCases.Registration;

public sealed class RegisterMemberUseCase(AppDbContext db)
{
    public async Task<RegistrationResponse> ExecuteAsync(RegistrationRequest request, CancellationToken cancellationToken)
    {
        if (!PhoneNumberNormalizer.TryNormalize(request.Phone, out var phone))
        {
            throw new UseCaseException(UseCaseErrorKind.InvalidInput, "invalid_phone", "The phone number is not valid.");
        }

        var master = await db.MasterMembers
            .SingleOrDefaultAsync(m => m.IsActive && m.PhoneNormalized == phone, cancellationToken);
        if (master is null || !NameMatcher.Matches(request.Name, master.FullName))
        {
            throw new UseCaseException(
                UseCaseErrorKind.RuleViolation,
                "no_master_match",
                "The phone number and name do not match the member list.");
        }

        var alreadyRegistered = await db.Profiles.AnyAsync(
            p => p.MasterMemberId == master.Id && p.Status == ProfileStatus.Active,
            cancellationToken);
        if (alreadyRegistered)
        {
            throw new UseCaseException(
                UseCaseErrorKind.Conflict,
                "already_registered",
                "This member is already registered.");
        }

        var now = DateTime.UtcNow;
        var profile = new Profile
        {
            MasterMemberId = master.Id,
            Name = request.Name.Trim(),
            PhoneNormalized = phone,
            Email = request.Email.TrimToNull(),
            Company = request.Company.TrimToNull(),
            BusinessField = request.BusinessField,
            JobTitle = request.JobTitle.TrimToNull(),
            Address = request.Address.TrimToNull(),
            Certification = request.Certification.TrimToNull(),
            Hobby = request.Hobby.TrimToNull(),
            ConsentAt = now,
            Status = ProfileStatus.Active,
            CreatedAt = now,
            Links = (request.Links ?? [])
                .Select(link => new ProfileLink { Label = link.Label.Trim(), Url = link.Url.Trim() })
                .ToList(),
        };
        db.Profiles.Add(profile);
        await db.SaveChangesAsync(cancellationToken);

        return new RegistrationResponse(profile.Id);
    }
}
