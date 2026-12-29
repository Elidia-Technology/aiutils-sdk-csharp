namespace AiUtils.Sdk.Exceptions;

/// <summary>Indicates a scope or IP restriction violation (HTTP 403).</summary>
public sealed class ForbiddenException : AiUtilsException
{
    public ForbiddenException(string message) : base(message, 403)
    {
    }
}
