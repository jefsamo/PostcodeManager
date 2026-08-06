using System.ComponentModel.DataAnnotations;

namespace Postcode.Api.Contracts.Requests;

public sealed class BulkCreatePostcodesRequest
{
    [Required]
    [MinLength(
        1,
        ErrorMessage = "At least one postcode record is required.")]
    [MaxLength(
        1000,
        ErrorMessage = "A maximum of 1,000 postcode records can be uploaded at once.")]
    public IReadOnlyCollection<CreatePostcodeRequest> Records { get; init; } =
        Array.Empty<CreatePostcodeRequest>();
}