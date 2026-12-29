namespace AiUtils.Sdk.Exceptions;

/// <summary>Indicates the developer's wallet does not have enough DT balance to complete the request (HTTP 402).</summary>
public sealed class InsufficientDtException : AiUtilsException
{
    public InsufficientDtException(string message) : base(message, 402)
    {
    }
}
