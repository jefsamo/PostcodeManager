namespace Postcode.Api.Contracts.Responses;

public sealed class PostcodeResponse
{
    public required Guid Id { get; init; }

    public required string Postcode { get; init; }

    public required double Latitude { get; init; }

    public required double Longitude { get; init; }

    public required DateTimeOffset CreatedAtUtc { get; init; }

    public required DateTimeOffset UpdatedAtUtc { get; init; }
}