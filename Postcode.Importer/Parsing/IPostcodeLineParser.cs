using Postcode.Importer.Models;

namespace Postcode.Importer.Parsing;

public interface IPostcodeLineParser
{
    bool TryParse(
        string line,
        out ParsedPostcode? postcode,
        out string? errorMessage);
}