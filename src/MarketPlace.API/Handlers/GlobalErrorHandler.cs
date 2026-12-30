using System.Diagnostics;
using MarketPlace.Domain.Common.BaseErrors;
using MarketPlace.Domain.Common.Enums;
using MarketPlace.Domain.Common.ResultPattern;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Handlers;

public static class GlobalErrorHandler
{
    public static IActionResult ToActionResult(this BaseError baseError, HttpContext? httpContext = null)
    {
        var status = (int)baseError.StatusCode;
        var problemDetails = new ProblemDetails
        {
            Title = baseError.Title,
            Status = status,
            Detail = baseError.Message,
            Type = GetProblemType(status),
            Instance = httpContext is null ? null : $"{httpContext.Request.Method} {httpContext.Request.Path}",
        };

        problemDetails.Extensions["traceId"] = httpContext?.TraceIdentifier ?? Activity.Current?.Id;
        problemDetails.Extensions["timestamp"] = DateTime.UtcNow;
        problemDetails.Extensions["code"] = baseError.Code;

        return new ObjectResult(problemDetails)
        {
            StatusCode = status,
        };
    }

    public static IActionResult ToActionResult<T>(this Result<T> result, HttpContext? httpContext = null)
    {
        return result.IsSuccess
            ? new OkObjectResult(result.Value)
            : result.Error!.ToActionResult(httpContext);
    }

    public static IActionResult ToActionResult(this Result result, HttpContext? httpContext = null)
    {
        return result.IsFailure
            ? result.Error!.ToActionResult(httpContext)
            : new NoContentResult();
    }

    private static string GetProblemType(int statusCode) =>
        statusCode switch
        {
            400 => "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            401 => "https://tools.ietf.org/html/rfc9110#section-15.5.2",
            403 => "https://tools.ietf.org/html/rfc9110#section-15.5.4",
            404 => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
            409 => "https://tools.ietf.org/html/rfc9110#section-15.5.10",
            422 => "https://tools.ietf.org/html/rfc9110#section-15.5.21",
            503 => "https://tools.ietf.org/html/rfc9110#section-15.6.4",
            _ => "https://tools.ietf.org/html/rfc9110#section-15.6.1",
        };
}