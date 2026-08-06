using Postcode.Api.Models;

namespace Postcode.Api.Repositories;

public interface IPostcodeRepository
{
    PagedResult<PostcodeRecord> GetAll(
     int pageNumber,
     int pageSize);

    PostcodeRecord? GetByPostcode(string postcode);

    PostcodeRecord? Create(
        string postcode,
        double latitude,
        double longitude);

    PostcodeRecord? Update(
        string postcode,
        double latitude,
        double longitude);

    PostcodeRecord? Delete(string postcode);

    IReadOnlyCollection<CreatePostcodeResult> CreateMany(
    IEnumerable<PostcodeRecord> records);
}