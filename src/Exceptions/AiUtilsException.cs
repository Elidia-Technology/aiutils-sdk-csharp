namespace AiUtils.Sdk.Exceptions;

/// <summary>
/// Base exception for all AiUtils SDK errors.
/// </summary>
public class AiUtilsException : Exception
{
    /// <summary>The HTTP status code returned by the API, or 0 if the error occurred before a response was received.</summary>
    public int StatusCode { get; }

    /// <summary>The raw error detail extracted from the API response body.</summary>
    public string ApiMessage { get; }

    /// <summary>The machine-readable <c>error.code</c> from the API response body, if present (e.g. <c>invalid_parameters</c>).</summary>
    public string? Code { get; internal set; }

    public AiUtilsException(string message, int statusCode)
        : base(FormatMessage(message, statusCode))
    {
        ApiMessage = message;
        StatusCode = statusCode;
    }

    public AiUtilsException(string message, int statusCode, Exception innerException)
        : base(FormatMessage(message, statusCode), innerException)
    {
        ApiMessage = message;
        StatusCode = statusCode;
    }

    private static string FormatMessage(string message, int statusCode)
    {
        return statusCode > 0
            ? $"aiutils: {message} (HTTP {statusCode})"
            : $"aiutils: {message}";
    }
}
