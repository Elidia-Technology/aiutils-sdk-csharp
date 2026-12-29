namespace AiUtils.Sdk.Exceptions;

/// <summary>Indicates an invalid or expired API key (HTTP 401).</summary>
public sealed class AuthenticationException : AiUtilsException
{
    public AuthenticationException(string message) : base(message, 401)
    {
    }
}
