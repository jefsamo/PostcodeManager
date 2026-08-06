using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Postcode.Importer.Models;

namespace Postcode.Importer.Api;

public sealed class PostcodeApiClient : IPostcodeApiClient
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public PostcodeApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PostcodeUploadResult> CreateAsync(
        ParsedPostcode postcode,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(postcode);

        var request = new CreatePostcodeRequest(
            postcode.Postcode,
            postcode.Latitude,
            postcode.Longitude);

        try
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    "api/v1/postcodes",
                    request,
                    cancellationToken);

            if (response.StatusCode == HttpStatusCode.Created)
            {
                return new PostcodeUploadResult(
                    PostcodeUploadStatus.Created);
            }

            string responseBody =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            string errorMessage =
                ExtractErrorMessage(responseBody)
                ?? $"The API returned HTTP " +
                $"{(int)response.StatusCode} " +
                $"{response.ReasonPhrase}.";

            return response.StatusCode switch
            {
                HttpStatusCode.Conflict =>
                    new PostcodeUploadResult(
                        PostcodeUploadStatus.Duplicate,
                        errorMessage),

                HttpStatusCode.BadRequest =>
                    new PostcodeUploadResult(
                        PostcodeUploadStatus.Rejected,
                        errorMessage),

                _ =>
                    new PostcodeUploadResult(
                        PostcodeUploadStatus.Failed,
                        errorMessage)
            };
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            return new PostcodeUploadResult(
                PostcodeUploadStatus.Failed,
                "The request to the API timed out.");
        }
        catch (HttpRequestException exception)
        {
            return new PostcodeUploadResult(
                PostcodeUploadStatus.Failed,
                $"Could not connect to the API: {exception.Message}");
        }
    }

    public async Task<BulkUploadResult> CreateManyAsync(
     IReadOnlyCollection<ParsedPostcode> postcodes,
     CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(postcodes);

        if (postcodes.Count == 0)
        {
            return new BulkUploadResult(
                CreatedCount: 0,
                DuplicateCount: 0,
                RejectedCount: 0,
                Results: Array.Empty<BulkUploadItemResult>());
        }

        var request = new BulkCreatePostcodesRequest(
            postcodes
                .Select(postcode => new CreatePostcodeRequest(
                    postcode.Postcode,
                    postcode.Latitude,
                    postcode.Longitude))
                .ToArray());

        try
        {
            using HttpResponseMessage response =
                await _httpClient.PostAsJsonAsync(
                    "api/v1/postcodes/bulk",
                    request,
                    cancellationToken);

            string responseBody =
                await response.Content.ReadAsStringAsync(
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string message =
                    ExtractErrorMessage(responseBody)
                    ?? $"The API returned HTTP " +
                    $"{(int)response.StatusCode} " +
                    $"{response.ReasonPhrase}.";

                throw new HttpRequestException(message);
            }

            BulkCreatePostcodesResponse? apiResponse =
                JsonSerializer.Deserialize<BulkCreatePostcodesResponse>(
                    responseBody,
                    JsonOptions);

            if (apiResponse is null)
            {
                throw new InvalidOperationException(
                    "The API returned an empty bulk-upload response.");
            }

            BulkUploadItemResult[] results =
                apiResponse.Results
                    .Select(item => new BulkUploadItemResult(
                        item.Postcode,
                        item.Status,
                        item.Message))
                    .ToArray();

            return new BulkUploadResult(
                apiResponse.CreatedCount,
                apiResponse.DuplicateCount,
                apiResponse.RejectedCount,
                results);
        }
        catch (OperationCanceledException)
            when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                "The bulk request to the API timed out.");
        }
    }

    private sealed record BulkCreatePostcodesRequest(
    IReadOnlyCollection<CreatePostcodeRequest> Records);

    private sealed class BulkCreatePostcodesResponse
    {
        public int TotalReceived { get; init; }

        public int CreatedCount { get; init; }

        public int DuplicateCount { get; init; }

        public int RejectedCount { get; init; }

        public IReadOnlyCollection<BulkPostcodeItemResponse> Results
        {
            get;
            init;
        } = Array.Empty<BulkPostcodeItemResponse>();
    }

    private sealed class BulkPostcodeItemResponse
    {
        public string Postcode { get; init; } = string.Empty;

        public string Status { get; init; } = string.Empty;

        public string? Message { get; init; }
    }
    private static string? ExtractErrorMessage(
        string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return null;
        }

        try
        {
            ApiProblemDetails? problemDetails =
                JsonSerializer.Deserialize<ApiProblemDetails>(
                    responseBody,
                    JsonOptions);

            string? validationError = problemDetails?
                .Errors?
                .SelectMany(error => error.Value)
                .FirstOrDefault();

            return validationError
                ?? problemDetails?.Detail
                ?? problemDetails?.Title
                ?? responseBody;
        }
        catch (JsonException)
        {
            return responseBody;
        }
    }

    private sealed record CreatePostcodeRequest(
        string Postcode,
        double Latitude,
        double Longitude);

    private sealed class ApiProblemDetails
    {
        public string? Title { get; init; }

        public string? Detail { get; init; }

        public int? Status { get; init; }

        public Dictionary<string, string[]>? Errors { get; init; }
    }
}