using System.Text.RegularExpressions;

namespace Postcode.Api.Validation;

public static class PostcodeNormalizer
{
    private static readonly Regex UkPostcodeRegex = new(
        @"^(GIR 0AA|(?:[A-PR-UWYZ][0-9][0-9A-HJKPSTUW]?|[A-PR-UWYZ][A-HK-Y][0-9][0-9ABEHMNPRV-Y]?) [0-9][ABD-HJLNP-UW-Z]{2})$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static string Normalize(string postcode)
    {
        if (string.IsNullOrWhiteSpace(postcode))
        {
            return string.Empty;
        }

        string compactPostcode = string.Concat(
            postcode
                .Where(character => !char.IsWhiteSpace(character))
                .Select(char.ToUpperInvariant));

        if (compactPostcode.Length < 5)
        {
            return compactPostcode;
        }

        string outwardCode = compactPostcode[..^3];
        string inwardCode = compactPostcode[^3..];

        return $"{outwardCode} {inwardCode}";
    }

    public static bool IsValid(string postcode)
    {
        string normalizedPostcode = Normalize(postcode);

        return UkPostcodeRegex.IsMatch(normalizedPostcode);
    }
}