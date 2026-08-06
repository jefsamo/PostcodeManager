using Microsoft.AspNetCore.Mvc;
using Postcode.Api.Contracts.Requests;
using Postcode.Api.Contracts.Responses;
using Postcode.Api.Services;
using Postcode.Api.Services.Results;

namespace Postcode.Api.Controllers;

[ApiController]
[Route("api/v1/postcodes")]
public sealed class PostcodesController : ControllerBase
{
    private readonly IPostcodeService _postcodeService;

    public PostcodesController(
        IPostcodeService postcodeService)
    {
        _postcodeService = postcodeService;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(PagedResponse<PostcodeResponse>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    public ActionResult<PagedResponse<PostcodeResponse>> GetAll(
        [FromQuery] PaginationQuery query)
    {
        ServiceResult<PagedResponse<PostcodeResponse>> result =
            _postcodeService.GetAll(query);

        return Ok(result.Value);
    }

    [HttpGet("{postcode}")]
    [ProducesResponseType(
        typeof(PostcodeResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public ActionResult<PostcodeResponse> GetByPostcode(
        string postcode)
    {
        ServiceResult<PostcodeResponse> result =
            _postcodeService.GetByPostcode(postcode);

        return ToActionResult(result);
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(PostcodeResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public ActionResult<PostcodeResponse> Create(
        [FromBody] CreatePostcodeRequest request)
    {
        ServiceResult<PostcodeResponse> result =
            _postcodeService.Create(request);

        if (result.Status == ServiceResultStatus.Created)
        {
            PostcodeResponse response = result.Value!;

            return CreatedAtAction(
                nameof(GetByPostcode),
                new { postcode = response.Postcode },
                response);
        }

        return ToActionResult(result);
    }

    [HttpPut("{postcode}")]
    [ProducesResponseType(
        typeof(PostcodeResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public ActionResult<PostcodeResponse> Update(
        string postcode,
        [FromBody] UpdatePostcodeRequest request)
    {
        ServiceResult<PostcodeResponse> result =
            _postcodeService.Update(postcode, request);

        return ToActionResult(result);
    }

    [HttpDelete("{postcode}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public ActionResult Delete(string postcode)
    {
       var result =
            _postcodeService.Delete(postcode);

        if (result.IsSuccess)
        {
            return NoContent();
        }

        return ToActionResult(result).Result;
    }

    [HttpPost("bulk")]
    [ProducesResponseType(
        typeof(BulkCreatePostcodesResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    public ActionResult<BulkCreatePostcodesResponse> BulkCreate(
        [FromBody] BulkCreatePostcodesRequest request)
    {
        ServiceResult<BulkCreatePostcodesResponse> result =
            _postcodeService.BulkCreate(request);

        return ToActionResult(result);
    }

    private ActionResult<T> ToActionResult<T>(
        ServiceResult<T> result)
    {
        return result.Status switch
        {
            ServiceResultStatus.Success =>
                Ok(result.Value),

            ServiceResultStatus.Invalid =>
                BadRequest(CreateProblemDetails(
                    result,
                    StatusCodes.Status400BadRequest)),

            ServiceResultStatus.NotFound =>
                NotFound(CreateProblemDetails(
                    result,
                    StatusCodes.Status404NotFound)),

            ServiceResultStatus.Conflict =>
                Conflict(CreateProblemDetails(
                    result,
                    StatusCodes.Status409Conflict)),

            _ => throw new InvalidOperationException(
                $"Unsupported service result status: {result.Status}")
        };
    }

    private static ProblemDetails CreateProblemDetails<T>(
        ServiceResult<T> result,
        int statusCode)
    {
        return new ProblemDetails
        {
            Title = result.Title,
            Detail = result.ErrorMessage,
            Status = statusCode
        };
    }
}