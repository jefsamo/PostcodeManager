namespace Postcode.Api.Contracts.Responses;

public sealed class PagedResponse<T>
{
    public required IReadOnlyCollection<T> Items { get; init; }

    public required int PageNumber { get; init; }

    public required int PageSize { get; init; }

    public required int TotalItems { get; init; }

    public required int TotalPages { get; init; }

    public required bool HasPreviousPage { get; init; }

    public required bool HasNextPage { get; init; }
}