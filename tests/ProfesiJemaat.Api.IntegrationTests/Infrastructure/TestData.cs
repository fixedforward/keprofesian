using ProfesiJemaat.Core.Data;

namespace ProfesiJemaat.Api.IntegrationTests.Infrastructure;

public static class TestData
{
    public const string MemberName = "Yakob Pattiraja";
    public const string MemberPhone = "6281211112222";
    public const string MemberEmail = "fake@example.test";

    public static MasterMember MasterMember(
        string fullName = MemberName,
        string phoneNormalized = MemberPhone,
        bool isActive = true) => new()
    {
        FullName = fullName,
        PhoneNormalized = phoneNormalized,
        IsActive = isActive,
        UpdatedAt = DateTime.UtcNow,
    };

    public static Profile Profile(
        string name,
        string phoneNormalized,
        string businessField = "Jasa Keuangan",
        ProfileStatus status = ProfileStatus.Active,
        string? company = null,
        string? jobTitle = null,
        string? address = null,
        string? hobby = null,
        string? certification = null,
        string email = MemberEmail) => new()
    {
        MasterMember = MasterMember(name, phoneNormalized),
        Name = name,
        PhoneNormalized = phoneNormalized,
        BusinessField = businessField,
        Company = company,
        JobTitle = jobTitle,
        Address = address,
        Hobby = hobby,
        Certification = certification,
        Email = email,
        Status = status,
        ConsentAt = DateTime.UtcNow,
        CreatedAt = DateTime.UtcNow,
    };
}
