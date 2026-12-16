using ProfesiJemaat.Common.Phones;

namespace ProfesiJemaat.Common.Tests.Phones;

public class PhoneNumberNormalizerTests
{
    [Fact]
    public void TryNormalize_LocalFormat_Returns62Format()
    {
        Assert.True(PhoneNumberNormalizer.TryNormalize("081211112222", out var normalized));
        Assert.Equal("6281211112222", normalized);
    }

    [Fact]
    public void TryNormalize_WithPlusSpacesAndDashes_Returns62Format()
    {
        Assert.True(PhoneNumberNormalizer.TryNormalize("+62 812-1111-2222", out var normalized));
        Assert.Equal("6281211112222", normalized);
    }

    [Fact]
    public void TryNormalize_Already62_ReturnsSame()
    {
        Assert.True(PhoneNumberNormalizer.TryNormalize("6281211112222", out var normalized));
        Assert.Equal("6281211112222", normalized);
    }

    [Fact]
    public void TryNormalize_MissingLeadingZero_Adds62()
    {
        Assert.True(PhoneNumberNormalizer.TryNormalize("8119990001", out var normalized));
        Assert.Equal("628119990001", normalized);
    }

    [Fact]
    public void TryNormalize_ShortestValid_ReturnsTrue()
    {
        Assert.True(PhoneNumberNormalizer.TryNormalize("819000111", out var normalized));
        Assert.Equal("62819000111", normalized);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("0812")]
    [InlineData("0812345678901234")]
    [InlineData("1234567890")]
    public void TryNormalize_InvalidInput_ReturnsFalse(string? input)
    {
        Assert.False(PhoneNumberNormalizer.TryNormalize(input, out _));
    }
}
