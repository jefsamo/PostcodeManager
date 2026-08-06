using System.ComponentModel.DataAnnotations;
using Postcode.Api.Validation;

namespace Postcode.Api.Contracts.Requests;

public sealed class CreatePostcodeRequest
{
    [Required(ErrorMessage = "Postcode is required.")]
    [UkPostcode]
    public string Postcode { get; init; } = string.Empty;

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