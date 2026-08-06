namespace Postcode.Api.Repositories;

public sealed record PagedResult<T>(
    IReadOnlyCollection<T> Items,
    int TotalItems);