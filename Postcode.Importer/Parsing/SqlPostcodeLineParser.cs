using System.Globalization;
using System.Text.RegularExpressions;
using Postcode.Importer.Models;

namespace Postcode.Importer.Parsing;

public sealed class SqlPostcodeLineParser : IPostcodeLineParser
{
    private static readonly Regex InsertStatementRegex = new(
        @"^\s*" +
        @"INSERT\s+INTO\s+\[postcodelatlng\]\s*" +
        @"\(\s*\[postcode\]\s*,\s*\[latitude\]\s*,\s*\[longitude\]\s*\)\s*" +
        @"VALUES\s*" +
        @"\(\s*'(?<postcode>[^']+)'\s*," +
        @"\s*'(?<latitude>[^']+)'\s*," +
        @"\s*'(?<longitude>[^']+)'\s*\)\s*;\s*$",
        RegexOptions.Compiled |
        RegexOptions.IgnoreCase |
        RegexOptions.CultureInvariant);

    public bool TryParse(
        string line,
        out ParsedPostcode? postcode,
        out string? errorMessage)
    {
        postcode = null;
        errorMessage = null;

        if (string.IsNullOrWhiteSpace(line))
        {
            errorMessage = "The line is empty.";
            return false;
        }

        Match match = InsertStatementRegex.Match(line);

        if (!match.Success)
        {
            errorMessage =
                "The line does not match the expected SQL INSERT format.";

            return false;
        }

        string postcodeValue =
            match.Groups["postcode"].Value.Trim();

        string latitudeValue =
            match.Groups["latitude"].Value.Trim();

        string longitudeValue =
            match.Groups["longitude"].Value.Trim();

        if (string.IsNullOrWhiteSpace(postcodeValue))
        {
            errorMessage = "The postcode value is missing.";
            return false;
        }

        if (!TryParseCoordinate(
                latitudeValue,
                out double latitude))
        {
            errorMessage =
                $"'{latitudeValue}' is not a valid latitude.";

            return false;
        }

        if (!TryParseCoordinate(
                longitudeValue,
                out double longitude))
        {
            errorMessage =
                $"'{longitudeValue}' is not a valid longitude.";

            return false;
        }

        if (latitude is < -90 or > 90)
        {
            errorMessage =
                $"Latitude '{latitude}' must be between -90 and 90.";

            return false;
        }

        if (longitude is < -180 or > 180)
        {
            errorMessage =
                $"Longitude '{longitude}' must be between -180 and 180.";

            return false;
        }

        postcode = new ParsedPostcode(
            postcodeValue,
            latitude,
            longitude);

        return true;
    }

    private static bool TryParseCoordinate(
        string value,
        out double coordinate)
    {
        bool parsed = double.TryParse(
            value,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out coordinate);

        return parsed && double.IsFinite(coordinate);
    }
}