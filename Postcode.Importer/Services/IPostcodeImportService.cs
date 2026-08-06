using Postcode.Importer.Configuration;
using Postcode.Importer.Models;

namespace Postcode.Importer.Services;

public interface IPostcodeImportService
{
    Task<ImportSummary> ImportAsync(
        ImporterOptions options,
        CancellationToken cancellationToken = default);
}