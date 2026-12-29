namespace AiUtils.Sdk.Exceptions;

/// <summary>Indicates too many requests were made in a given time window (HTTP 429).</summary>
public sealed class RateLimitException : AiUtilsException
{
    /// <summary>The raw value of the <c>Retry-After</c> response header, if present.</summary>
    public string? RetryAfter { get; }

    public RateLimitException(string message, string? retryAfter) : base(message, 429)
    {
        RetryAfter = retryAfter;
    }
}
