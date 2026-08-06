using Postcode.Api.Validation;

namespace Postcode.Api.Tests.Validation;

public sealed class PostcodeNormalizerTests
{
    [Theory]
    [InlineData("AB10 1XG", "AB10 1XG")]
    [InlineData("ab10 1xg", "AB10 1XG")]
    [InlineData("AB101XG", "AB10 1XG")]
    [InlineData(" ab10   1xg ", "AB10 1XG")]
    public void Normalize_ValidInput_ReturnsStandardFormat(
        string input,
        string expected)
    {
        string result = PostcodeNormalizer.Normalize(input);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("AB10 1XG")]
    [InlineData("ab101xg")]
    [InlineData("SW1A 1AA")]
    [InlineData("M1 1AE")]
    public void IsValid_ValidUkPostcode_ReturnsTrue(
        string postcode)
    {
        bool result = PostcodeNormalizer.IsValid(postcode);

        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("12345")]
    [InlineData("AB10")]
    public void IsValid_InvalidPostcode_ReturnsFalse(
        string postcode)
    {
        bool result = PostcodeNormalizer.IsValid(postcode);

        Assert.False(result);
    }
}