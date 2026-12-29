namespace AiUtils.Sdk.Exceptions;

/// <summary>Indicates the upstream AI provider returned an error (HTTP 502/503).</summary>
public sealed class ProviderException : AiUtilsException
{
    public ProviderException(string message, int statusCode) : base(message, statusCode)
    {
    }
}
