namespace Postcode.Importer.Configuration;

public sealed class ImporterOptions
{
    public const int DefaultBatchSize = 500;
    public const int MaximumBatchSize = 1000;

    public required string FilePath { get; init; }

    public required Uri ApiBaseUri { get; init; }

    public int BatchSize { get; init; } = DefaultBatchSize;
}