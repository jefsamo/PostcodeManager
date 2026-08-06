namespace Postcode.Api.Services.Results;

public sealed record ServiceResult<T>(
    ServiceResultStatus Status,
    T? Value = default,
    string? Title = null,
    string? ErrorMessage = null)
{
    public bool IsSuccess =>
        Status is ServiceResultStatus.Success
            or ServiceResultStatus.Created;

    public static ServiceResult<T> Success(T value)
    {
        return new ServiceResult<T>(
            ServiceResultStatus.Success,
            value);
    }

    public static ServiceResult<T> Created(T value)
    {
        return new ServiceResult<T>(
            ServiceResultStatus.Created,
            value);
    }

    public static ServiceResult<T> Invalid(
        string title,
        string message)
    {
        return new ServiceResult<T>(
            ServiceResultStatus.Invalid,
            Title: title,
            ErrorMessage: message);
    }

    public static ServiceResult<T> NotFound(
        string title,
        string message)
    {
        return new ServiceResult<T>(
            ServiceResultStatus.NotFound,
            Title: title,
            ErrorMessage: message);
    }

    public static ServiceResult<T> Conflict(
        string title,
        string message)
    {
        return new ServiceResult<T>(
            ServiceResultStatus.Conflict,
            Title: title,
            ErrorMessage: message);
    }
}