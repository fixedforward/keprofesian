using System.ComponentModel.DataAnnotations;

namespace ProfesiJemaat.Services.Registration;

public sealed record RegistrationLinkRequest(
    [Required, StringLength(100)] string Label,
    [Required, StringLength(500)] string Url) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var isHttpUrl = Uri.TryCreate(Url?.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        if (!isHttpUrl)
        {
            yield return new ValidationResult("The link must be an absolute http or https URL.", [nameof(Url)]);
        }
    }
}
