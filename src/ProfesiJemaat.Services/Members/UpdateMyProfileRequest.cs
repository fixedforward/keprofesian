using System.ComponentModel.DataAnnotations;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Registration;

namespace ProfesiJemaat.Services.Members;

public sealed record UpdateMyProfileRequest(
    [StringLength(200)] string? Company,
    [Required] string BusinessField,
    [StringLength(200)] string? JobTitle,
    [StringLength(500)] string? Address,
    [StringLength(500)] string? Certification,
    [StringLength(500)] string? Hobby,
    IReadOnlyList<RegistrationLinkRequest>? Links) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Categories.All.Contains(BusinessField))
        {
            yield return new ValidationResult("The business field is not in the list of categories.", [nameof(BusinessField)]);
        }

        if (Links is not null && Links.Any(link => link is null))
        {
            yield return new ValidationResult("A link cannot be empty.", [nameof(Links)]);
        }
    }
}
