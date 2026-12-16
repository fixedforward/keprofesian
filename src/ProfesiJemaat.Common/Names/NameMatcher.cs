namespace ProfesiJemaat.Common.Names;

public static class NameMatcher
{
    private const int MinFirstWordLength = 3;

    public static bool Matches(string? typedName, string masterName)
    {
        if (string.IsNullOrWhiteSpace(typedName))
        {
            return false;
        }

        var typedWords = SplitIntoWords(typedName);
        if (typedWords.Count == 0 || typedWords[0].Length < MinFirstWordLength)
        {
            return false;
        }

        var master = string.Concat(SplitIntoWords(masterName));
        return master.StartsWith(typedWords[0], StringComparison.Ordinal)
            && typedWords.All(word => master.Contains(word, StringComparison.Ordinal));
    }

    private static List<string> SplitIntoWords(string name) =>
        name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => new string(word.Where(char.IsLetter).ToArray()).ToLowerInvariant())
            .Where(word => word.Length > 0)
            .ToList();
}
