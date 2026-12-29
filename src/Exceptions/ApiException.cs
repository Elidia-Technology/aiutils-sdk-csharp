namespace AiUtils.Sdk.Exceptions;

/// <summary>A generic API error for any 4xx/5xx status code not covered by a more specific exception type.</summary>
public sealed class ApiException : AiUtilsException
{
    public ApiException(string message, int statusCode) : base(message, statusCode)
    {
    }
}
