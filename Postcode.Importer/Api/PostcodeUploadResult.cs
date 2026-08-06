namespace Postcode.Importer.Api;

public enum PostcodeUploadStatus
{
    Created,
    Duplicate,
    Rejected,
    Failed
}

public sealed record PostcodeUploadResult(
    PostcodeUploadStatus Status,
    string? Message = null);