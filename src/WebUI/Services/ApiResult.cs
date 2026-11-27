using System.Net;

namespace WebUI.Services;

public sealed class ApiResult<T>
{
    public bool IsSuccess { get; private init; }
    public T? Data { get; private init; }
    public string? ErrorMessage { get; private init; }
    public HttpStatusCode StatusCode { get; private init; }
    public bool IsUnauthorized { get; private init; }

    public static ApiResult<T> Success(T? data, HttpStatusCode statusCode = HttpStatusCode.OK) =>
        new() { IsSuccess = true, Data = data, StatusCode = statusCode };

    public static ApiResult<T> Failure(string message, HttpStatusCode statusCode, bool isUnauthorized = false) =>
        new()
        {
            IsSuccess = false,
            ErrorMessage = message,
            StatusCode = statusCode,
            IsUnauthorized = isUnauthorized
        };
}
