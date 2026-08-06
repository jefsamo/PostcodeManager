using Postcode.Importer.Models;

namespace Postcode.Importer.Api;

public interface IPostcodeApiClient
{
    Task<PostcodeUploadResult> CreateAsync(
        ParsedPostcode postcode,
        CancellationToken cancellationToken = default);

    Task<BulkUploadResult> CreateManyAsync(
     IReadOnlyCollection<ParsedPostcode> postcodes,
     CancellationToken cancellationToken = default);
}