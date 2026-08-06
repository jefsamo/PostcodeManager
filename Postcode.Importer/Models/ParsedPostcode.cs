namespace Postcode.Importer.Models;

public sealed record ParsedPostcode(
    string Postcode,
    double Latitude,
    double Longitude);