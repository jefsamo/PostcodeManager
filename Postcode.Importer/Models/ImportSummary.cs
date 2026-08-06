namespace Postcode.Importer.Models;

public sealed class ImportSummary
{
    public int LinesRead { get; set; }

    public int ParsedLines { get; set; }

    public int InvalidLines { get; set; }

    public int BlankLines { get; set; }

    public int UploadedRecords { get; set; }

    public int DuplicateRecords { get; set; }

    public int RejectedRecords { get; set; }

    public int FailedBatches { get; set; }

    public bool WasCancelled { get; set; }

    public bool WasSuccessful =>
        FailedBatches == 0 &&
        !WasCancelled;
}