using Microsoft.Extensions.Logging;
using Postcode.Importer.Abstractions;
using Postcode.Importer.Api;
using Postcode.Importer.Configuration;
using Postcode.Importer.Models;
using Postcode.Importer.Parsing;

namespace Postcode.Importer.Services;

public sealed class PostcodeImportService
    : IPostcodeImportService
{
    private readonly IPostcodeLineParser _parser;
    private readonly IPostcodeApiClient _apiClient;
    private readonly IConsoleWriter _consoleWriter;
    private readonly ILogger<PostcodeImportService> _logger;

    public PostcodeImportService(
        IPostcodeLineParser parser,
        IPostcodeApiClient apiClient,
        IConsoleWriter consoleWriter,
        ILogger<PostcodeImportService> logger)
    {
        _parser = parser;
        _apiClient = apiClient;
        _consoleWriter = consoleWriter;
        _logger = logger;
    }

    public async Task<ImportSummary> ImportAsync(
        ImporterOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);

        WriteHeader(options);

        _logger.LogInformation(
            "Starting postcode import. File: {FilePath}, " +
            "API: {ApiBaseUri}, Batch size: {BatchSize}",
            options.FilePath,
            options.ApiBaseUri,
            options.BatchSize);

        var summary = new ImportSummary();
        var batch =
            new List<ParsedPostcode>(options.BatchSize);

        try
        {
            foreach (string line in File.ReadLines(options.FilePath))
            {
                cancellationToken.ThrowIfCancellationRequested();

                summary.LinesRead++;

                if (string.IsNullOrWhiteSpace(line))
                {
                    summary.BlankLines++;
                    continue;
                }

                bool wasParsed = _parser.TryParse(
                    line,
                    out ParsedPostcode? postcode,
                    out string? parsingError);

                if (!wasParsed || postcode is null)
                {
                    summary.InvalidLines++;

                    _consoleWriter.WriteWarning(
                        $"[SKIPPED] Line {summary.LinesRead}: " +
                        $"{parsingError}");

                    _logger.LogWarning(
                        "Line {LineNumber} was skipped. Reason: {Reason}",
                        summary.LinesRead,
                        parsingError);

                    continue;
                }

                summary.ParsedLines++;
                batch.Add(postcode);

                if (batch.Count < options.BatchSize)
                {
                    continue;
                }

                await UploadBatchAsync(
                    batch,
                    summary,
                    cancellationToken);

                batch.Clear();
            }

            if (batch.Count > 0)
            {
                await UploadBatchAsync(
                    batch,
                    summary,
                    cancellationToken);
            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            summary.WasCancelled = true;
            summary.FailedBatches++;

            _consoleWriter.WriteWarning(
                "The import was cancelled.");

            _logger.LogWarning(
                "The postcode import was cancelled after reading " +
                "{LinesRead} lines",
                summary.LinesRead);
        }
        catch (Exception exception)
        {
            summary.FailedBatches++;

            _consoleWriter.WriteError(
                "The import stopped because a batch failed: " +
                exception.Message);

            _logger.LogError(
                exception,
                "The postcode import failed after reading " +
                "{LinesRead} lines",
                summary.LinesRead);
        }

        WriteSummary(summary);

        _logger.LogInformation(
            "Postcode import finished. Lines read: {LinesRead}, " +
            "Parsed: {ParsedLines}, Invalid: {InvalidLines}, " +
            "Blank: {BlankLines}, Uploaded: {UploadedRecords}, " +
            "Duplicates: {DuplicateRecords}, " +
            "Rejected: {RejectedRecords}, " +
            "Failed batches: {FailedBatches}",
            summary.LinesRead,
            summary.ParsedLines,
            summary.InvalidLines,
            summary.BlankLines,
            summary.UploadedRecords,
            summary.DuplicateRecords,
            summary.RejectedRecords,
            summary.FailedBatches);

        return summary;
    }

    private async Task UploadBatchAsync(
        IReadOnlyCollection<ParsedPostcode> batch,
        ImportSummary summary,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Uploading batch containing {BatchSize} records",
            batch.Count);

        BulkUploadResult result =
            await _apiClient.CreateManyAsync(
                batch,
                cancellationToken);

        summary.UploadedRecords += result.CreatedCount;
        summary.DuplicateRecords += result.DuplicateCount;
        summary.RejectedRecords += result.RejectedCount;

        WriteBatchResult(
            result,
            summary.LinesRead);

        _logger.LogInformation(
            "Batch completed. Created: {CreatedCount}, " +
            "Duplicates: {DuplicateCount}, " +
            "Rejected: {RejectedCount}",
            result.CreatedCount,
            result.DuplicateCount,
            result.RejectedCount);
    }

    private void WriteHeader(ImporterOptions options)
    {
        _consoleWriter.WriteInformation(
            "Postcode text-file importer");

        _consoleWriter.WriteInformation(
            "---------------------------");

        _consoleWriter.WriteInformation(
            $"File:       {options.FilePath}");

        _consoleWriter.WriteInformation(
            $"API:        {options.ApiBaseUri}");

        _consoleWriter.WriteInformation(
            $"Batch size: {options.BatchSize}");

        _consoleWriter.WriteInformation(string.Empty);
    }

    private void WriteBatchResult(
        BulkUploadResult result,
        int currentLine)
    {
        _consoleWriter.WriteSuccess(
            $"[BATCH COMPLETED] Up to line {currentLine}: " +
            $"created={result.CreatedCount}, " +
            $"duplicates={result.DuplicateCount}, " +
            $"rejected={result.RejectedCount}");

        foreach (BulkUploadItemResult item in result.Results)
        {
            if (!string.Equals(
                    item.Status,
                    "Rejected",
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            _consoleWriter.WriteWarning(
                $"[API REJECTED] {item.Postcode}: " +
                $"{item.Message}");
        }
    }

    private void WriteSummary(ImportSummary summary)
    {
        _consoleWriter.WriteInformation(string.Empty);
        _consoleWriter.WriteInformation("Import summary");
        _consoleWriter.WriteInformation("--------------");

        _consoleWriter.WriteInformation(
            $"Lines read:        {summary.LinesRead}");

        _consoleWriter.WriteInformation(
            $"Parsed lines:      {summary.ParsedLines}");

        _consoleWriter.WriteInformation(
            $"Invalid lines:     {summary.InvalidLines}");

        _consoleWriter.WriteInformation(
            $"Blank lines:       {summary.BlankLines}");

        _consoleWriter.WriteInformation(
            $"Uploaded records:  {summary.UploadedRecords}");

        _consoleWriter.WriteInformation(
            $"Duplicate records: {summary.DuplicateRecords}");

        _consoleWriter.WriteInformation(
            $"Rejected records:  {summary.RejectedRecords}");

        _consoleWriter.WriteInformation(
            $"Failed batches:    {summary.FailedBatches}");
    }
}