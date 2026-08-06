namespace Postcode.Api.Contracts.Responses;

public sealed class BulkCreatePostcodesResponse
{
    public required int TotalReceived { get; init; }

    public required int CreatedCount { get; init; }

    public required int DuplicateCount { get; init; }

    public required int RejectedCount { get; init; }

    public required IReadOnlyCollection<BulkPostcodeItemResult> Results
    {
        get;
        init;
    }
}