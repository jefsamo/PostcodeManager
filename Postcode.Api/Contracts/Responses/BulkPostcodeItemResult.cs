namespace Postcode.Api.Contracts.Responses;

public enum BulkPostcodeItemStatus
{
    Created,
    Duplicate,
    Rejected
}

public sealed class BulkPostcodeItemResult
{
    public required string Postcode { get; init; }

    public required BulkPostcodeItemStatus Status { get; init; }

    public string? Message { get; init; }

    public PostcodeResponse? Record { get; init; }
}