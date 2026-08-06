using System.Collections.Concurrent;
using Postcode.Api.Models;
using Postcode.Api.Validation;

namespace Postcode.Api.Repositories;

public sealed class InMemoryPostcodeRepository : IPostcodeRepository
{
    private readonly ConcurrentDictionary<string, PostcodeRecord> _records =
        new(StringComparer.OrdinalIgnoreCase);

    public PagedResult<PostcodeRecord> GetAll(
        int pageNumber,
        int pageSize)
    {
        int skip = (pageNumber - 1) * pageSize;

        PostcodeRecord[] items = _records.Values
            .OrderBy(record => record.Postcode)
            .Skip(skip)
            .Take(pageSize)
            .ToArray();

        return new PagedResult<PostcodeRecord>(
            items,
            _records.Count);
    }

    public PostcodeRecord? GetByPostcode(string postcode)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(postcode);

        return _records.TryGetValue(
            normalizedPostcode,
            out PostcodeRecord? record)
                ? record
                : null;
    }

    public PostcodeRecord? Create(
        string postcode,
        double latitude,
        double longitude)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(postcode);

        var record = new PostcodeRecord
        {
            Id = Guid.NewGuid(),
            Postcode = normalizedPostcode,
            Latitude = latitude,
            Longitude = longitude,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow
        };

        bool wasAdded = _records.TryAdd(
            normalizedPostcode,
            record);

        return wasAdded ? record : null;
    }

    public PostcodeRecord? Update(
        string postcode,
        double latitude,
        double longitude)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(postcode);

        while (true)
        {
            if (!_records.TryGetValue(
                    normalizedPostcode,
                    out PostcodeRecord? existingRecord))
            {
                return null;
            }

            var updatedRecord = new PostcodeRecord
            {
                Id = existingRecord.Id,
                Postcode = existingRecord.Postcode,
                Latitude = latitude,
                Longitude = longitude,
                CreatedAtUtc = existingRecord.CreatedAtUtc,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            };

            bool wasUpdated = _records.TryUpdate(
                normalizedPostcode,
                updatedRecord,
                existingRecord);

            if (wasUpdated)
            {
                return updatedRecord;
            }

            // Another request changed the record between our read and update.
            // Retry using the latest value.
        }
    }

    public PostcodeRecord? Delete(string postcode)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(postcode);

        return _records.TryRemove(
            normalizedPostcode,
            out PostcodeRecord? deletedRecord)
                ? deletedRecord
                : null;
    }

    public IReadOnlyCollection<CreatePostcodeResult> CreateMany(
        IEnumerable<PostcodeRecord> records)
    {
        ArgumentNullException.ThrowIfNull(records);

        var results = new List<CreatePostcodeResult>();

        foreach (PostcodeRecord record in records)
        {
            string normalizedPostcode =
                PostcodeNormalizer.Normalize(record.Postcode);

            var normalizedRecord = new PostcodeRecord
            {
                Id = record.Id,
                Postcode = normalizedPostcode,
                Latitude = record.Latitude,
                Longitude = record.Longitude,
                CreatedAtUtc = record.CreatedAtUtc,
                UpdatedAtUtc = record.UpdatedAtUtc
            };

            bool wasAdded = _records.TryAdd(
                normalizedPostcode,
                normalizedRecord);

            results.Add(
                wasAdded
                    ? new CreatePostcodeResult(
                        CreatePostcodeStatus.Created,
                        normalizedPostcode,
                        normalizedRecord)
                    : new CreatePostcodeResult(
                        CreatePostcodeStatus.Duplicate,
                        normalizedPostcode));
        }

        return results;
    }
}