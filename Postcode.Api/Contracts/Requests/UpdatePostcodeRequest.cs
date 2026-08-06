using System.ComponentModel.DataAnnotations;

namespace Postcode.Api.Contracts.Requests;

public sealed class UpdatePostcodeRequest
{
    [Range(
        -90d,
        90d,
        ErrorMessage = "Latitude must be between -90 and 90.")]
    public double Latitude { get; init; }

    [Range(
        -180d,
        180d,
        ErrorMessage = "Longitude must be between -180 and 180.")]
    public double Longitude { get; init; }
}