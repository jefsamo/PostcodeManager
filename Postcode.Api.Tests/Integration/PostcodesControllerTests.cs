using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Postcode.Api.Tests.Integration;

public sealed class PostcodesControllerTests
{

    private static HttpClient CreateClient()
    {
        var factory = new CustomWebApplicationFactory();

        return factory.CreateClient();
    }
    [Fact]
    public async Task GetAll_WhenNoRecordsExist_ReturnsEmptyPage()
    {
        await using var factory =
            new CustomWebApplicationFactory();

        using HttpClient client =
            factory.CreateClient();

        HttpResponseMessage response =
            await client.GetAsync(
                "/api/v1/postcodes?pageNumber=1&pageSize=20");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        PagedPostcodeResponse? result =
            await response.Content
                .ReadFromJsonAsync<PagedPostcodeResponse>();

        Assert.NotNull(result);
        Assert.Empty(result.Items);

        Assert.Equal(1, result.PageNumber);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(0, result.TotalItems);
        Assert.Equal(0, result.TotalPages);
        Assert.False(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedRecord()
    {
        await using var factory = new CustomWebApplicationFactory();

        using HttpClient client = factory.CreateClient();
        
        var request = new CreatePostcodeRequest(
            "AB10 1XG",
            57.144165,
            -2.114848);

        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/v1/postcodes",
                request);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        PostcodeResponse? created =
            await response.Content
                .ReadFromJsonAsync<PostcodeResponse>();

        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("AB10 1XG", created.Postcode);
        Assert.Equal(57.144165, created.Latitude, 6);
        Assert.Equal(-2.114848, created.Longitude, 6);

        Assert.NotNull(response.Headers.Location);

        Assert.Contains(
            "/api/v1/postcodes/",
            response.Headers.Location.ToString());
    }

    [Fact]
    public async Task Create_DuplicatePostcode_ReturnsConflict()
    {
        await using var factory = new CustomWebApplicationFactory();

        using HttpClient client = factory.CreateClient();

        var firstRequest = new CreatePostcodeRequest(
            "AB10 1XP",
            57.144272,
            -2.114143);

        var duplicateRequest = new CreatePostcodeRequest(
            "ab101xp",
            57.150000,
            -2.120000);

        HttpResponseMessage firstResponse =
            await client.PostAsJsonAsync(
                "/api/v1/postcodes",
                firstRequest);

        HttpResponseMessage duplicateResponse =
            await client.PostAsJsonAsync(
                "/api/v1/postcodes",
                duplicateRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            firstResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Conflict,
            duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task Create_InvalidCoordinates_ReturnsBadRequest()
    {
        await using var factory = new CustomWebApplicationFactory();

        using HttpClient client = factory.CreateClient();


        var request = new CreatePostcodeRequest(
            "AB10 1XQ",
            100,
            -200);

        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/v1/postcodes",
                request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task GetByPostcode_ExistingRecord_ReturnsRecord()
    {
        await using var factory = new CustomWebApplicationFactory();

        using HttpClient client = factory.CreateClient();

        var request = new CreatePostcodeRequest(
            "AB10 1XR",
            57.144700,
            -2.113900);

        HttpResponseMessage createResponse =
            await client.PostAsJsonAsync(
                "/api/v1/postcodes",
                request);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        HttpResponseMessage getResponse =
            await client.GetAsync(
                "/api/v1/postcodes/AB10%201XR");

        Assert.Equal(
            HttpStatusCode.OK,
            getResponse.StatusCode);

        PostcodeResponse? record =
            await getResponse.Content
                .ReadFromJsonAsync<PostcodeResponse>();

        Assert.NotNull(record);
        Assert.Equal("AB10 1XR", record.Postcode);
    }

    [Fact]
    public async Task GetByPostcode_MissingRecord_ReturnsNotFound()
    {
        await using var factory = new CustomWebApplicationFactory();

        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response =
            await client.GetAsync(
                "/api/v1/postcodes/SW1A%201AA");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task Update_ExistingRecord_ReturnsUpdatedRecord()
    {
        await using var factory = new CustomWebApplicationFactory();

        using HttpClient client = factory.CreateClient();

        var createRequest = new CreatePostcodeRequest(
            "AB10 1XS",
            57.144165,
            -2.114848);

        HttpResponseMessage createResponse =
            await client.PostAsJsonAsync(
                "/api/v1/postcodes",
                createRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var updateRequest = new UpdatePostcodeRequest(
            58.100000,
            -3.200000);

        HttpResponseMessage updateResponse =
            await client.PutAsJsonAsync(
                "/api/v1/postcodes/AB10%201XS",
                updateRequest);

        Assert.Equal(
            HttpStatusCode.OK,
            updateResponse.StatusCode);

        PostcodeResponse? updated =
            await updateResponse.Content
                .ReadFromJsonAsync<PostcodeResponse>();

        Assert.NotNull(updated);
        Assert.Equal("AB10 1XS", updated.Postcode);
        Assert.Equal(58.100000, updated.Latitude, 6);
        Assert.Equal(-3.200000, updated.Longitude, 6);
    }

    [Fact]
    public async Task Delete_ExistingRecord_ReturnsNoContent()
    {
        await using var factory = new CustomWebApplicationFactory();

        using HttpClient client = factory.CreateClient();

        var request = new CreatePostcodeRequest(
            "AB10 1XT",
            57.144165,
            -2.114848);

        HttpResponseMessage createResponse =
            await client.PostAsJsonAsync(
                "/api/v1/postcodes",
                request);

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        HttpResponseMessage deleteResponse =
            await client.DeleteAsync(
                "/api/v1/postcodes/AB10%201XT");

        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode);

        HttpResponseMessage getResponse =
            await client.GetAsync(
                "/api/v1/postcodes/AB10%201XT");

        Assert.Equal(
            HttpStatusCode.NotFound,
            getResponse.StatusCode);
    }


    private sealed record CreatePostcodeRequest(
        string Postcode,
        double Latitude,
        double Longitude);

    private sealed record UpdatePostcodeRequest(
        double Latitude,
        double Longitude);

    private sealed record BulkCreatePostcodesRequest(
        IReadOnlyCollection<CreatePostcodeRequest> Records);

    private sealed class PostcodeResponse
    {
        public Guid Id { get; init; }

        public string Postcode { get; init; } = string.Empty;

        public double Latitude { get; init; }

        public double Longitude { get; init; }

        public DateTimeOffset CreatedAtUtc { get; init; }

        public DateTimeOffset UpdatedAtUtc { get; init; }
    }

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

    private sealed class PagedPostcodeResponse
    {
        public IReadOnlyCollection<PostcodeResponse> Items { get; init; }
            = Array.Empty<PostcodeResponse>();

        public int PageNumber { get; init; }

        public int PageSize { get; init; }

        public int TotalItems { get; init; }

        public int TotalPages { get; init; }

        public bool HasPreviousPage { get; init; }

        public bool HasNextPage { get; init; }
    }
}