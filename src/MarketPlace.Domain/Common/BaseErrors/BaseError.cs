using MarketPlace.Domain.Common.Enums;

namespace MarketPlace.Domain.Common.BaseErrors;

public abstract class BaseError(string title, string message, StatusCode statusCode)
{
    public string Title { get; } = title;
    public string Message { get; } = message;
    public StatusCode StatusCode { get; } = statusCode;
    public string Code { get; } = GenerateCode(title);

    public static BaseError None() => new GeneralError(string.Empty, string.Empty, StatusCode.InternalServerError);


    public static BaseError BadRequest(string title, string message) => new GeneralError(title, message, StatusCode.BadRequest); 
    public static BaseError InternalServerError(string title, string message) => new GeneralError(title, message, StatusCode.InternalServerError);
    public static BaseError Conflict(string title, string message) => new GeneralError(title, message, StatusCode.Conflict);
    public static BaseError NotFound(string title, string message) => new GeneralError(title, message, StatusCode.NotFound);
    public static BaseError Forbidden(string title, string message) => new GeneralError(title, message, StatusCode.Forbidden);
    public static BaseError Validation(string title, string message) => new GeneralError(title, message, StatusCode.Validation);
    public static BaseError Unauthorized(string title, string message) => new GeneralError(title, message, StatusCode.Unauthorized);

    private static string GenerateCode(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return "error";
        }

        var chars = title
            .Trim()
            .ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '_')
            .ToArray();

        var code = new string(chars);
        while (code.Contains("__", StringComparison.Ordinal))
        {
            code = code.Replace("__", "_", StringComparison.Ordinal);
        }

        return code.Trim('_');
    }
}