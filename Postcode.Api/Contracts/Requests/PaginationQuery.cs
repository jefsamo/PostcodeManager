using System.ComponentModel.DataAnnotations;

namespace Postcode.Api.Contracts.Requests;

public sealed class PaginationQuery
{
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Page number must be greater than zero.")]
    public int PageNumber { get; init; } = 1;

    [Range(
        1,
        100,
        ErrorMessage = "Page size must be between 1 and 100.")]
    public int PageSize { get; init; } = 20;
}