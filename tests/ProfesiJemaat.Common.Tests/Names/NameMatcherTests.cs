using ProfesiJemaat.Common.Names;

namespace ProfesiJemaat.Common.Tests.Names;

public class NameMatcherTests
{
    [Theory]
    [InlineData("Yakob Pattiraja", "Yakob Pattiraja")]
    [InlineData("yakob pattiraja", "Yakob Pattiraja")]
    [InlineData("Roberto Lumi", "RobertoLumi")]
    public void Matches_SameNameAnyCaseOrSpacing_ReturnsTrue(string typed, string master)
    {
        Assert.True(NameMatcher.Matches(typed, master));
    }

    [Fact]
    public void Matches_MiddleInitialLeftOut_ReturnsTrue()
    {
        Assert.True(NameMatcher.Matches("Hendra Nainggolan", "Hendra T. Nainggolan"));
    }

    [Fact]
    public void Matches_FirstNameOnly_ReturnsTrue()
    {
        Assert.True(NameMatcher.Matches("Yakob", "Yakob Pattiraja"));
    }

    [Theory]
    [InlineData("Pattiraja")]
    [InlineData("Yakob Lumi")]
    [InlineData("Budi Hartono")]
    public void Matches_WrongOrMissingFirstName_ReturnsFalse(string typed)
    {
        Assert.False(NameMatcher.Matches(typed, "Yakob Pattiraja"));
    }

    [Theory]
    [InlineData("Ya")]
    [InlineData("")]
    [InlineData(null)]
    public void Matches_TooShortOrEmpty_ReturnsFalse(string? typed)
    {
        Assert.False(NameMatcher.Matches(typed, "Yakob Pattiraja"));
    }
}
