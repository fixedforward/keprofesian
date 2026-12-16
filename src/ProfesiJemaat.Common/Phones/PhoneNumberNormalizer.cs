namespace ProfesiJemaat.Common.Phones;

public static class PhoneNumberNormalizer
{
    private const string CountryCode = "62";
    private const int MinLength = 11;
    private const int MaxLength = 15;

    public static bool TryNormalize(string? input, out string normalized)
    {
        normalized = string.Empty;
        if (input is null)
        {
            return false;
        }

        var digits = new string(input.Where(char.IsAsciiDigit).ToArray());
        string candidate;
        if (digits.StartsWith('0'))
        {
            candidate = CountryCode + digits[1..];
        }
        else if (digits.StartsWith(CountryCode))
        {
            candidate = digits;
        }
        else if (digits.StartsWith('8'))
        {
            candidate = CountryCode + digits;
        }
        else
        {
            return false;
        }

        if (candidate.Length < MinLength || candidate.Length > MaxLength)
        {
            return false;
        }

        normalized = candidate;
        return true;
    }
}
