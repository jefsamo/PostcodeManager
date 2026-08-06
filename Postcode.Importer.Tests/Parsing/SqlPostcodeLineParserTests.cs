using Postcode.Importer.Models;
using Postcode.Importer.Parsing;

namespace Postcode.Importer.Tests.Parsing;

public sealed class SqlPostcodeLineParserTests
{
    private readonly SqlPostcodeLineParser _parser = new();

    [Fact]
    public void TryParse_ValidInsertStatement_ReturnsParsedPostcode()
    {
        // Arrange
        const string line =
            "INSERT INTO [postcodelatlng] " +
            "([postcode],[latitude],[longitude]) " +
            "VALUES ('AB10 1XG','57.144165','-2.114848');";

        // Act
        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        // Assert
        Assert.True(result);
        Assert.NotNull(postcode);
        Assert.Null(errorMessage);

        Assert.Equal("AB10 1XG", postcode.Postcode);
        Assert.Equal(57.144165, postcode.Latitude, precision: 6);
        Assert.Equal(-2.114848, postcode.Longitude, precision: 6);
    }

    [Fact]
    public void TryParse_LowercaseSql_ReturnsParsedPostcode()
    {
        const string line =
            "insert into [postcodelatlng] " +
            "([postcode],[latitude],[longitude]) " +
            "values ('AB10 1XP','57.144272','-2.114143');";

        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.True(result);
        Assert.NotNull(postcode);
        Assert.Null(errorMessage);
        Assert.Equal("AB10 1XP", postcode.Postcode);
    }

    [Fact]
    public void TryParse_ExtraWhitespace_ReturnsParsedPostcode()
    {
        const string line =
            "  INSERT INTO [postcodelatlng] " +
            "( [postcode] , [latitude] , [longitude] ) " +
            "VALUES ( 'AB10 1XQ' , '57.144700' , '-2.113900' );  ";

        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.True(result);
        Assert.NotNull(postcode);
        Assert.Null(errorMessage);
        Assert.Equal("AB10 1XQ", postcode.Postcode);
    }

    [Fact]
    public void TryParse_EmptyLine_ReturnsFailure()
    {
        bool result = _parser.TryParse(
            string.Empty,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.False(result);
        Assert.Null(postcode);
        Assert.Equal("The line is empty.", errorMessage);
    }

    [Fact]
    public void TryParse_InvalidSqlFormat_ReturnsFailure()
    {
        const string line = "This is not a SQL insert statement.";

        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.False(result);
        Assert.Null(postcode);
        Assert.Equal(
            "The line does not match the expected SQL INSERT format.",
            errorMessage);
    }

    [Fact]
    public void TryParse_InvalidLatitude_ReturnsFailure()
    {
        const string line =
            "INSERT INTO [postcodelatlng] " +
            "([postcode],[latitude],[longitude]) " +
            "VALUES ('AB10 1XR','INVALID','-2.113500');";

        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.False(result);
        Assert.Null(postcode);
        Assert.Equal(
            "'INVALID' is not a valid latitude.",
            errorMessage);
    }

    [Fact]
    public void TryParse_LatitudeOutsideRange_ReturnsFailure()
    {
        const string line =
            "INSERT INTO [postcodelatlng] " +
            "([postcode],[latitude],[longitude]) " +
            "VALUES ('AB10 1XS','100.123','-2.113000');";

        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.False(result);
        Assert.Null(postcode);
        Assert.Contains(
            "must be between -90 and 90",
            errorMessage);
    }

    [Fact]
    public void TryParse_LongitudeOutsideRange_ReturnsFailure()
    {
        const string line =
            "INSERT INTO [postcodelatlng] " +
            "([postcode],[latitude],[longitude]) " +
            "VALUES ('AB10 1XT','57.144165','200.50');";

        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.False(result);
        Assert.Null(postcode);
        Assert.Contains(
            "must be between -180 and 180",
            errorMessage);
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    public void TryParse_NonFiniteLatitude_ReturnsFailure(
        string latitude)
    {
        string line =
            "INSERT INTO [postcodelatlng] " +
            "([postcode],[latitude],[longitude]) " +
            $"VALUES ('AB10 1XU','{latitude}','-2.114848');";

        bool result = _parser.TryParse(
            line,
            out ParsedPostcode? postcode,
            out string? errorMessage);

        Assert.False(result);
        Assert.Null(postcode);
        Assert.NotNull(errorMessage);
    }
}