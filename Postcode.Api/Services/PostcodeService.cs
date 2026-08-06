using Postcode.Api.Contracts.Requests;
using Postcode.Api.Contracts.Responses;
using Postcode.Api.Models;
using Postcode.Api.Repositories;
using Postcode.Api.Services.Results;
using Postcode.Api.Validation;

namespace Postcode.Api.Services;

public sealed class PostcodeService : IPostcodeService
{
    private readonly IPostcodeRepository _postcodeRepository;
    private readonly ILogger<PostcodeService> _logger;

    public PostcodeService(
        IPostcodeRepository postcodeRepository,
        ILogger<PostcodeService> logger)
    {
        _postcodeRepository = postcodeRepository;
        _logger = logger;
    }

    public ServiceResult<PagedResponse<PostcodeResponse>> GetAll(
        PaginationQuery query)
    {
        _logger.LogInformation(
            "Retrieving postcode page {PageNumber} with page size {PageSize}",
            query.PageNumber,
            query.PageSize);

        PagedResult<PostcodeRecord> result =
            _postcodeRepository.GetAll(
                query.PageNumber,
                query.PageSize);

        int totalPages = result.TotalItems == 0
            ? 0
            : (int)Math.Ceiling(
                result.TotalItems / (double)query.PageSize);

        PostcodeResponse[] items = result.Items
            .Select(MapToResponse)
            .ToArray();

        var response = new PagedResponse<PostcodeResponse>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalItems = result.TotalItems,
            TotalPages = totalPages,
            HasPreviousPage = query.PageNumber > 1,
            HasNextPage = query.PageNumber < totalPages
        };

        _logger.LogInformation(
            "Returned {ReturnedCount} postcode records from {TotalItems} total records",
            items.Length,
            result.TotalItems);

        return ServiceResult<PagedResponse<PostcodeResponse>>
            .Success(response);
    }

    public ServiceResult<PostcodeResponse> GetByPostcode(
        string postcode)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(postcode);

        _logger.LogInformation(
            "Looking up postcode {Postcode}",
            normalizedPostcode);

        if (!PostcodeNormalizer.IsValid(normalizedPostcode))
        {
            _logger.LogWarning(
                "Lookup rejected because postcode {Postcode} is invalid",
                normalizedPostcode);

            return ServiceResult<PostcodeResponse>.Invalid(
                "Invalid postcode",
                "The supplied postcode is not a valid UK postcode.");
        }

        var record = _postcodeRepository.GetByPostcode(normalizedPostcode);

        if (record is null)
        {
            _logger.LogWarning(
                "Postcode {Postcode} was not found",
                normalizedPostcode);

            return ServiceResult<PostcodeResponse>.NotFound(
                "Postcode not found",
                $"No record was found for postcode '{normalizedPostcode}'.");
        }

        _logger.LogInformation(
            "Postcode {Postcode} was retrieved successfully",
            normalizedPostcode);

        return ServiceResult<PostcodeResponse>.Success(MapToResponse(record));
    }

    public ServiceResult<PostcodeResponse> Create(
        CreatePostcodeRequest request)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(request.Postcode);

        _logger.LogInformation(
            "Creating postcode record for {Postcode}",
            normalizedPostcode);

        var createdRecord = _postcodeRepository.Create(
                normalizedPostcode,
                request.Latitude,
                request.Longitude);

        if (createdRecord is null)
        {
            _logger.LogWarning(
                "Postcode creation failed because {Postcode} already exists",
                normalizedPostcode);

            return ServiceResult<PostcodeResponse>.Conflict(
                "Postcode already exists",
                $"A record for postcode '{normalizedPostcode}' already exists.");
        }

        _logger.LogInformation(
            "Postcode {Postcode} was created with ID {PostcodeId}",
            createdRecord.Postcode,
            createdRecord.Id);

        return ServiceResult<PostcodeResponse>.Created(MapToResponse(createdRecord));
    }

    public ServiceResult<PostcodeResponse> Update(
        string postcode,
        UpdatePostcodeRequest request)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(postcode);

        _logger.LogInformation(
            "Updating postcode {Postcode}",
            normalizedPostcode);

        if (!PostcodeNormalizer.IsValid(normalizedPostcode))
        {
            _logger.LogWarning(
                "Update rejected because postcode {Postcode} is invalid",
                normalizedPostcode);

            return ServiceResult<PostcodeResponse>.Invalid(
                "Invalid postcode",
                "The supplied postcode is not a valid UK postcode.");
        }

        var updatedRecord = _postcodeRepository.Update(
                normalizedPostcode,
                request.Latitude,
                request.Longitude);

        if (updatedRecord is null)
        {
            _logger.LogWarning(
                "Update failed because postcode {Postcode} was not found",
                normalizedPostcode);

            return ServiceResult<PostcodeResponse>.NotFound(
                "Postcode not found",
                $"No record was found for postcode '{normalizedPostcode}'.");
        }

        _logger.LogInformation(
            "Postcode {Postcode} was updated successfully",
            normalizedPostcode);

        return ServiceResult<PostcodeResponse>.Success(
            MapToResponse(updatedRecord));
    }

    public ServiceResult<bool> Delete(string postcode)
    {
        string normalizedPostcode =
            PostcodeNormalizer.Normalize(postcode);

        _logger.LogInformation(
            "Deleting postcode {Postcode}",
            normalizedPostcode);

        if (!PostcodeNormalizer.IsValid(normalizedPostcode))
        {
            _logger.LogWarning(
                "Delete rejected because postcode {Postcode} is invalid",
                normalizedPostcode);

            return ServiceResult<bool>.Invalid(
                "Invalid postcode",
                "The supplied postcode is not a valid UK postcode.");
        }

        PostcodeRecord? deletedRecord =
            _postcodeRepository.Delete(normalizedPostcode);

        if (deletedRecord is null)
        {
            _logger.LogWarning(
                "Delete failed because postcode {Postcode} was not found",
                normalizedPostcode);

            return ServiceResult<bool>.NotFound(
                "Postcode not found",
                $"No record was found for postcode '{normalizedPostcode}'.");
        }

        _logger.LogInformation(
            "Postcode {Postcode} was deleted successfully",
            normalizedPostcode);

        return ServiceResult<bool>.Success(true);
    }

    public ServiceResult<BulkCreatePostcodesResponse> BulkCreate(
        BulkCreatePostcodesRequest request)
    {
        _logger.LogInformation(
            "Bulk postcode request received with {RecordCount} records",
            request.Records.Count);

        var validRecords = new List<PostcodeRecord>();
        var rejectedResults = new List<BulkPostcodeItemResult>();

        foreach (CreatePostcodeRequest item in request.Records)
        {
            string normalizedPostcode =
                PostcodeNormalizer.Normalize(item.Postcode);

            string? validationMessage =
                ValidateBulkItem(
                    normalizedPostcode,
                    item.Latitude,
                    item.Longitude);

            if (validationMessage is not null)
            {
                rejectedResults.Add(new BulkPostcodeItemResult
                {
                    Postcode = normalizedPostcode,
                    Status = BulkPostcodeItemStatus.Rejected,
                    Message = validationMessage
                });

                continue;
            }

            DateTimeOffset now = DateTimeOffset.UtcNow;

            validRecords.Add(new PostcodeRecord
            {
                Id = Guid.NewGuid(),
                Postcode = normalizedPostcode,
                Latitude = item.Latitude,
                Longitude = item.Longitude,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            });
        }

        IReadOnlyCollection<CreatePostcodeResult> repositoryResults =
            _postcodeRepository.CreateMany(validRecords);

        BulkPostcodeItemResult[] createdAndDuplicateResults =
            repositoryResults
                .Select(MapBulkResult)
                .ToArray();

        BulkPostcodeItemResult[] allResults =
            createdAndDuplicateResults
                .Concat(rejectedResults)
                .ToArray();

        var response = new BulkCreatePostcodesResponse
        {
            TotalReceived = request.Records.Count,

            CreatedCount = allResults.Count(
                result =>
                    result.Status ==
                    BulkPostcodeItemStatus.Created),

            DuplicateCount = allResults.Count(
                result =>
                    result.Status ==
                    BulkPostcodeItemStatus.Duplicate),

            RejectedCount = allResults.Count(
                result =>
                    result.Status ==
                    BulkPostcodeItemStatus.Rejected),

            Results = allResults
        };

        _logger.LogInformation(
            "Bulk postcode request completed. Created: {CreatedCount}, " +
            "Duplicates: {DuplicateCount}, Rejected: {RejectedCount}",
            response.CreatedCount,
            response.DuplicateCount,
            response.RejectedCount);

        return ServiceResult<BulkCreatePostcodesResponse>
            .Success(response);
    }

    private static string? ValidateBulkItem(
        string postcode,
        double latitude,
        double longitude)
    {
        if (!PostcodeNormalizer.IsValid(postcode))
        {
            return "The supplied postcode is not a valid UK postcode.";
        }

        if (latitude is < -90 or > 90)
        {
            return "Latitude must be between -90 and 90.";
        }

        if (longitude is < -180 or > 180)
        {
            return "Longitude must be between -180 and 180.";
        }

        return null;
    }

    private static BulkPostcodeItemResult MapBulkResult(
        CreatePostcodeResult result)
    {
        if (result.Status == CreatePostcodeStatus.Created)
        {
            return new BulkPostcodeItemResult
            {
                Postcode = result.Postcode,
                Status = BulkPostcodeItemStatus.Created,
                Record = MapToResponse(result.Record!)
            };
        }

        return new BulkPostcodeItemResult
        {
            Postcode = result.Postcode,
            Status = BulkPostcodeItemStatus.Duplicate,
            Message = "A record with this postcode already exists."
        };
    }

    private static PostcodeResponse MapToResponse(
        PostcodeRecord record)
    {
        return new PostcodeResponse
        {
            Id = record.Id,
            Postcode = record.Postcode,
            Latitude = record.Latitude,
            Longitude = record.Longitude,
            CreatedAtUtc = record.CreatedAtUtc,
            UpdatedAtUtc = record.UpdatedAtUtc
        };
    }
}