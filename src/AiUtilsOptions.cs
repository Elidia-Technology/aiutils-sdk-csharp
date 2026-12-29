using System.Net.Http;

namespace AiUtils.Sdk;

/// <summary>
/// Configuration options for <see cref="AiUtilsClient"/>.
/// </summary>
public sealed class AiUtilsOptions
{
    /// <summary>Default base URL for the AiUtils Developer API.</summary>
    public const string DefaultBaseUrl = "https://developer-api.aiutils.io";

    /// <summary>Default request timeout.</summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);

    /// <summary>Default maximum number of retries on 429/5xx responses.</summary>
    public const int DefaultMaxRetries = 2;

    /// <summary>The API base URL. Defaults to the production AiUtils Developer API.</summary>
    public string BaseUrl { get; set; } = DefaultBaseUrl;

    /// <summary>The HTTP request timeout. Defaults to 60 seconds.</summary>
    public TimeSpan Timeout { get; set; } = DefaultTimeout;

    /// <summary>Maximum number of automatic retries on HTTP 429/5xx responses. Defaults to 2.</summary>
    public int MaxRetries { get; set; } = DefaultMaxRetries;

    /// <summary>
    /// Optional custom <see cref="HttpClient"/> instance. When set, <see cref="AiUtilsClient"/>
    /// will not create or own its own HttpClient, and will not dispose the supplied instance.
    /// Useful for testing or for routing traffic through a proxy/handler.
    /// </summary>
    public HttpClient? HttpClient { get; set; }
}
