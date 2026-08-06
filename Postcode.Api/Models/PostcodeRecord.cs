namespace Postcode.Api.Models;

public sealed class PostcodeRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Postcode { get; set; }

    public double Latitude { get; init; }

    public double Longitude { get; init; }

    public DateTimeOffset CreatedAtUtc { get; init; } = DateTimeOffset.UtcNow;

    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}