using Postcode.Api.Models;
using Postcode.Api.Repositories;

namespace Postcode.Api.Tests.Repositories;

public sealed class InMemoryPostcodeRepositoryTests
{
    private readonly InMemoryPostcodeRepository _repository = new();

    [Fact]
    public void Create_NewPostcode_ReturnsCreatedRecord()
    {
        PostcodeRecord? result = _repository.Create(
            "AB10 1XG",
            57.144165,
            -2.114848);

        Assert.NotNull(result);
        Assert.Equal("AB10 1XG", result.Postcode);
        Assert.Equal(57.144165, result.Latitude, precision: 6);
        Assert.Equal(-2.114848, result.Longitude, precision: 6);
    }

    [Fact]
    public void Create_DuplicatePostcode_ReturnsNull()
    {
        _repository.Create(
            "AB10 1XG",
            57.144165,
            -2.114848);

        PostcodeRecord? duplicate = _repository.Create(
            "ab101xg",
            57.150000,
            -2.120000);

        Assert.Null(duplicate);
    }

    [Fact]
    public void GetByPostcode_ExistingRecord_ReturnsRecord()
    {
        _repository.Create(
            "AB10 1XG",
            57.144165,
            -2.114848);

        PostcodeRecord? result =
            _repository.GetByPostcode("ab101xg");

        Assert.NotNull(result);
        Assert.Equal("AB10 1XG", result.Postcode);
    }

    [Fact]
    public void GetByPostcode_MissingRecord_ReturnsNull()
    {
        PostcodeRecord? result =
            _repository.GetByPostcode("AB10 1XG");

        Assert.Null(result);
    }

    [Fact]
    public void GetAll_MultipleRecords_ReturnsRecordsOrderedByPostcode()
    {
        _repository.Create("AB10 1XP", 57.1, -2.1);
        _repository.Create("AB10 1XG", 57.2, -2.2);
        _repository.Create("AB10 1XQ", 57.3, -2.3);

        PagedResult<PostcodeRecord> result =
            _repository.GetAll(
                pageNumber: 1,
                pageSize: 20);

        string[] postcodes = result.Items
            .Select(record => record.Postcode)
            .ToArray();

        Assert.Equal(3, result.TotalItems);

        Assert.Equal(
            new[]
            {
            "AB10 1XG",
            "AB10 1XP",
            "AB10 1XQ"
            },
            postcodes);
    }

    [Fact]
    public void Update_ExistingRecord_UpdatesCoordinates()
    {
        PostcodeRecord? created = _repository.Create(
            "AB10 1XG",
            57.144165,
            -2.114848);

        PostcodeRecord? updated = _repository.Update(
            "AB10 1XG",
            58.000000,
            -3.000000);

        Assert.NotNull(created);
        Assert.NotNull(updated);

        Assert.Equal(created.Id, updated.Id);
        Assert.Equal(created.CreatedAtUtc, updated.CreatedAtUtc);

        Assert.Equal(58.000000, updated.Latitude, precision: 6);
        Assert.Equal(-3.000000, updated.Longitude, precision: 6);

        Assert.True(
            updated.UpdatedAtUtc >= created.UpdatedAtUtc);
    }

    [Fact]
    public void Update_MissingRecord_ReturnsNull()
    {
        PostcodeRecord? result = _repository.Update(
            "AB10 1XG",
            58.000000,
            -3.000000);

        Assert.Null(result);
    }

    [Fact]
    public void Delete_ExistingRecord_RemovesAndReturnsRecord()
    {
        _repository.Create(
            "AB10 1XG",
            57.144165,
            -2.114848);

        PostcodeRecord? deleted =
            _repository.Delete("AB10 1XG");

        PostcodeRecord? stored =
            _repository.GetByPostcode("AB10 1XG");

        Assert.NotNull(deleted);
        Assert.Null(stored);
    }

    [Fact]
    public void Delete_MissingRecord_ReturnsNull()
    {
        PostcodeRecord? result =
            _repository.Delete("AB10 1XG");

        Assert.Null(result);
    }

    [Fact]
    public void CreateMany_ContainsDuplicates_ReturnsCorrectStatuses()
    {
        DateTimeOffset now = DateTimeOffset.UtcNow;

        var records = new[]
        {
        new PostcodeRecord
        {
            Postcode = "AB10 1XG",
            Latitude = 57.1,
            Longitude = -2.1,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        },
        new PostcodeRecord
        {
            Postcode = "AB10 1XG",
            Latitude = 57.2,
            Longitude = -2.2,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        }
    };

        IReadOnlyCollection<CreatePostcodeResult> results =
            _repository.CreateMany(records);

        Assert.Equal(2, results.Count);

        Assert.Single(
            results,
            result =>
                result.Status == CreatePostcodeStatus.Created);

        Assert.Single(
            results,
            result =>
                result.Status == CreatePostcodeStatus.Duplicate);

        PagedResult<PostcodeRecord> storedRecords =
            _repository.GetAll(
                pageNumber: 1,
                pageSize: 20);

        Assert.Single(storedRecords.Items);
        Assert.Equal(1, storedRecords.TotalItems);
    }
}