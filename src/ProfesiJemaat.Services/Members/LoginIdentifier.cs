using ProfesiJemaat.Common.Errors;
using ProfesiJemaat.Common.Phones;

namespace ProfesiJemaat.Services.Members;

public sealed record LoginIdentifier(string? Email, string? PhoneNormalized)
{
    public static LoginIdentifier Parse(string input)
    {
        var trimmed = input.Trim();
        if (trimmed.Contains('@'))
        {
            return new LoginIdentifier(trimmed.ToLowerInvariant(), null);
        }

        if (PhoneNumberNormalizer.TryNormalize(trimmed, out var phone))
        {
            return new LoginIdentifier(null, phone);
        }

        throw new ServiceException(
            ServiceErrorKind.InvalidInput,
            "invalid_identifier",
            "Fill in your email address or phone number.");
    }
}
