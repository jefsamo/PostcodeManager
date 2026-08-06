using Postcode.Api.Contracts.Requests;
using Postcode.Api.Contracts.Responses;
using Postcode.Api.Services.Results;

namespace Postcode.Api.Services;

public interface IPostcodeService
{
    ServiceResult<PagedResponse<PostcodeResponse>> GetAll(
        PaginationQuery query);

    ServiceResult<PostcodeResponse> GetByPostcode(
        string postcode);

    ServiceResult<PostcodeResponse> Create(
        CreatePostcodeRequest request);

    ServiceResult<PostcodeResponse> Update(
        string postcode,
        UpdatePostcodeRequest request);

    ServiceResult<bool> Delete(
        string postcode);

    ServiceResult<BulkCreatePostcodesResponse> BulkCreate(
        BulkCreatePostcodesRequest request);
}