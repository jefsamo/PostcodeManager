namespace Postcode.Importer.Api;

public sealed record BulkUploadResult(
    int CreatedCount,
    int DuplicateCount,
    int RejectedCount,
    IReadOnlyCollection<BulkUploadItemResult> Results);

public sealed record BulkUploadItemResult(
    string Postcode,
    string Status,
    string? Message);