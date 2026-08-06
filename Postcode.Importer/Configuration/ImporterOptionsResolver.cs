using Postcode.Importer.Abstractions;

namespace Postcode.Importer.Configuration;

public sealed class ImporterOptionsResolver
{
    private readonly IPathResolver _pathResolver;

    public ImporterOptionsResolver(IPathResolver pathResolver)
    {
        _pathResolver = pathResolver;
    }

    public bool TryResolve(
        string[] args,
        out ImporterOptions? options,
        out string? errorMessage)
    {
        options = null;
        errorMessage = null;

        string filePath =
            _pathResolver.ResolveFilePath(args);

        if (!File.Exists(filePath))
        {
            errorMessage =
                $"The text file was not found: {filePath}";

            return false;
        }

        Uri? apiBaseUri = ResolveApiBaseUri(args);

        if (apiBaseUri is null)
        {
            errorMessage =
                "The API URL was not provided or is invalid." +
                Environment.NewLine +
                "Use: --api \"https://localhost:7089\"";

            return false;
        }

        int batchSize = ResolveBatchSize(args);

        options = new ImporterOptions
        {
            FilePath = filePath,
            ApiBaseUri = apiBaseUri,
            BatchSize = batchSize
        };

        return true;
    }

    private int ResolveBatchSize(string[] args)
    {
        string? value =
            _pathResolver.GetNamedArgument(
                args,
                "--batch-size");

        if (int.TryParse(value, out int batchSize) &&
            batchSize is >= 1 and <= ImporterOptions.MaximumBatchSize)
        {
            return batchSize;
        }

        return ImporterOptions.DefaultBatchSize;
    }

    private Uri? ResolveApiBaseUri(string[] args)
    {
        string? configuredApiUrl =
            _pathResolver.GetNamedArgument(
                args,
                "--api");

        string? apiUrl =
            configuredApiUrl ??
            Environment.GetEnvironmentVariable(
                "POSTCODE_API_URL");

        if (string.IsNullOrWhiteSpace(apiUrl))
        {
            return null;
        }

        apiUrl = apiUrl
            .Trim()
            .Trim('"')
            .TrimEnd('/');

        if (!Uri.TryCreate(
                $"{apiUrl}/",
                UriKind.Absolute,
                out Uri? uri))
        {
            return null;
        }

        bool usesHttp =
            uri.Scheme.Equals(
                Uri.UriSchemeHttp,
                StringComparison.OrdinalIgnoreCase);

        bool usesHttps =
            uri.Scheme.Equals(
                Uri.UriSchemeHttps,
                StringComparison.OrdinalIgnoreCase);

        return usesHttp || usesHttps
            ? uri
            : null;
    }
}