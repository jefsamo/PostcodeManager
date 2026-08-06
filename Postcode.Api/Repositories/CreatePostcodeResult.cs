using Postcode.Api.Models;

namespace Postcode.Api.Repositories;

public enum CreatePostcodeStatus
{
    Created,
    Duplicate
}

public sealed record CreatePostcodeResult(
    CreatePostcodeStatus Status,
    string Postcode,
    PostcodeRecord? Record = null);