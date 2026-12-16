using System.ComponentModel.DataAnnotations;
using ProfesiJemaat.Core.Data;
using ProfesiJemaat.Services.Otp;

namespace ProfesiJemaat.Services.Registration;

public sealed record RegistrationRequest(
    [Required, StringLength(200)] string Name,
    [Required, StringLength(50)] string Phone,
    [Required, StringLength(200)] string Email,
    [StringLength(200)] string? Company,
    [Required] string BusinessField,
    [StringLength(200)] string? JobTitle,
    [StringLength(500)] string? Address,
    [StringLength(500)] string? Certification,
    [StringLength(500)] string? Hobby,
    IReadOnlyList<RegistrationLinkRequest>? Links,
    bool Consent,
    OtpLanguage Language = OtpLanguage.Id) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!Consent)
        {
            yield return new ValidationResult("Consent is required.", [nameof(Consent)]);
        }

        if (!Categories.All.Contains(BusinessField))
        {
            yield return new ValidationResult("The business field is not in the list of categories.", [nameof(BusinessField)]);
        }

        if (!new EmailAddressAttribute().IsValid(Email?.Trim()))
        {
            yield return new ValidationResult("The email address is not valid.", [nameof(Email)]);
        }

        if (Links is not null && Links.Any(link => link is null))
        {
            yield return new ValidationResult("A link cannot be empty.", [nameof(Links)]);
        }
    }
}
