using Microsoft.AspNetCore.Mvc;

namespace GrillHouse.Api.Common;

public enum ResultErrorKind
{
    None,
    NotFound,
    BadRequest,
    Conflict
}

public record ServiceResult<T>(
    bool IsSuccess,
    T? Value = default,
    ResultErrorKind ErrorKind = ResultErrorKind.None,
    string? ErrorMessage = null)
{
    public static ServiceResult<T> Ok(T value) => new(true, value);
    public static ServiceResult<T> NotFound(string message) => new(false, default, ResultErrorKind.NotFound, message);
    public static ServiceResult<T> BadRequest(string message) => new(false, default, ResultErrorKind.BadRequest, message);
    public static ServiceResult<T> Conflict(string message) => new(false, default, ResultErrorKind.Conflict, message);
}

public static class ServiceResultExtensions
{
    public static ActionResult<T> ToActionResult<T>(this ControllerBase controller, ServiceResult<T> result) =>
        result.ErrorKind switch
        {
            ResultErrorKind.None       => controller.Ok(result.Value),
            ResultErrorKind.NotFound   => controller.Problem(detail: result.ErrorMessage, statusCode: StatusCodes.Status404NotFound),
            ResultErrorKind.BadRequest => controller.Problem(detail: result.ErrorMessage, statusCode: StatusCodes.Status400BadRequest),
            ResultErrorKind.Conflict   => controller.Problem(detail: result.ErrorMessage, statusCode: StatusCodes.Status409Conflict),
            _                          => controller.Problem(detail: result.ErrorMessage, statusCode: StatusCodes.Status500InternalServerError)
        };
}