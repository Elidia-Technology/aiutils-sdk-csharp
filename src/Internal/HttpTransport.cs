using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AiUtils.Sdk.Exceptions;

namespace AiUtils.Sdk.Internal;

/// <summary>
/// Handles request construction, retries with exponential backoff, and error classification
/// for all AiUtils API calls. Not part of the public API surface.
/// </summary>
internal sealed class HttpTransport : IDisposable
{
    private const string ApiVersion = "2026-07-01";
    private const string SdkVersion = "1.0.0";

    private readonly HttpClient _httpClient;
    private readonly bool _ownsHttpClient;
    private readonly string _baseUrl;
    private readonly string _apiKey;
    private readonly int _maxRetries;

    public HttpTransport(string apiKey, AiUtilsOptions options)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException("API key must not be null or empty.", nameof(apiKey));
        }

        _apiKey = apiKey;
        _baseUrl = (options.BaseUrl ?? AiUtilsOptions.DefaultBaseUrl).TrimEnd('/');
        _maxRetries = options.MaxRetries;

        if (options.HttpClient != null)
        {
            _httpClient = options.HttpClient;
            _ownsHttpClient = false;
        }
        else
        {
            _httpClient = new HttpClient { Timeout = options.Timeout };
            _ownsHttpClient = true;
        }
    }

    /// <summary>Sends a request and deserializes the JSON response body into <typeparamref name="T"/>.</summary>
    public async Task<T> SendAsync<T>(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        using var response = await ExecuteWithRetryAsync(method, path, body, cancellationToken).ConfigureAwait(false);
        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using (stream.ConfigureAwait(false))
        {
            var result = await JsonSerializer.DeserializeAsync<T>(stream, JsonDefaults.Options, cancellationToken).ConfigureAwait(false);
            if (result is null)
            {
                throw new ApiException("Received an empty or null response body from the API.", 0);
            }
            return result;
        }
    }

    /// <summary>Sends a request, discarding any response body.</summary>
    public async Task SendAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        using var response = await ExecuteWithRetryAsync(method, path, body, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends a GET request with query-string parameters and deserializes the response.</summary>
    public Task<T> GetWithQueryAsync<T>(string path, IReadOnlyDictionary<string, string?>? query, CancellationToken cancellationToken)
    {
        return SendAsync<T>(HttpMethod.Get, BuildQueryPath(path, query), null, cancellationToken);
    }

    /// <summary>Sends a request and returns the raw response body bytes (e.g. for binary downloads like PDFs).</summary>
    public async Task<byte[]> SendRawAsync(HttpMethod method, string path, CancellationToken cancellationToken)
    {
        using var response = await ExecuteWithRetryAsync(method, path, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Opens a streaming (SSE) request. The caller is responsible for disposing the returned
    /// <see cref="HttpResponseMessage"/> once done reading its content stream.
    /// </summary>
    public async Task<HttpResponseMessage> SendStreamAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        var request = BuildRequest(method, path, body);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

        var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        var statusCode = (int)response.StatusCode;
        var errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var (detail, code) = ExtractError(errorBody);
        var retryAfter = GetRetryAfter(response);
        response.Dispose();
        throw ClassifyError(statusCode, detail, retryAfter, code);
    }

    /// <summary>Sends a multipart/form-data request (used for file uploads) and deserializes the JSON response.</summary>
    public async Task<T> SendMultipartAsync<T>(string path, HttpContent content, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, _baseUrl + path) { Content = content };
        ApplyCommonHeaders(request);

        var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        try
        {
            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
                var (detail, code) = ExtractError(errorBody);
                var retryAfter = GetRetryAfter(response);
                throw ClassifyError(statusCode, detail, retryAfter, code);
            }

            var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            var result = await JsonSerializer.DeserializeAsync<T>(stream, JsonDefaults.Options, cancellationToken).ConfigureAwait(false);
            if (result is null)
            {
                throw new ApiException("Received an empty or null response body from the API.", 0);
            }
            return result;
        }
        finally
        {
            response.Dispose();
        }
    }

    private async Task<HttpResponseMessage> ExecuteWithRetryAsync(
        HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        AiUtilsException? lastError = null;

        for (var attempt = 0; attempt <= _maxRetries; attempt++)
        {
            if (attempt > 0)
            {
                var backoff = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));
                await Task.Delay(backoff, cancellationToken).ConfigureAwait(false);
            }

            HttpResponseMessage response;
            try
            {
                var request = BuildRequest(method, path, body);
                response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                lastError = new ApiException($"Request failed: {ex.Message}", 0);
                if (attempt < _maxRetries)
                {
                    continue;
                }
                throw lastError;
            }

            if (response.IsSuccessStatusCode)
            {
                return response;
            }

            var statusCode = (int)response.StatusCode;
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            var (detail, code) = ExtractError(errorBody);
            var retryAfter = GetRetryAfter(response);
            response.Dispose();
            lastError = ClassifyError(statusCode, detail, retryAfter, code);

            if ((statusCode == 429 || statusCode >= 500) && attempt < _maxRetries)
            {
                if (!string.IsNullOrEmpty(retryAfter) && int.TryParse(retryAfter, out var seconds))
                {
                    await Task.Delay(TimeSpan.FromSeconds(seconds), cancellationToken).ConfigureAwait(false);
                }
                continue;
            }

            throw lastError;
        }

        throw lastError ?? new ApiException("Request failed after retries", 0);
    }

    private HttpRequestMessage BuildRequest(HttpMethod method, string path, object? body)
    {
        var request = new HttpRequestMessage(method, _baseUrl + path);
        ApplyCommonHeaders(request);

        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, body.GetType(), JsonDefaults.Options);
            var content = new StringContent(json, Encoding.UTF8);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            request.Content = content;
        }

        return request;
    }

    private void ApplyCommonHeaders(HttpRequestMessage request)
    {
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + _apiKey);
        request.Headers.TryAddWithoutValidation("API-Version", ApiVersion);
        request.Headers.TryAddWithoutValidation("User-Agent", "aiutils-csharp/" + SdkVersion);
    }

    private static string BuildQueryPath(string path, IReadOnlyDictionary<string, string?>? query)
    {
        if (query == null || query.Count == 0)
        {
            return path;
        }

        var parts = new List<string>();
        foreach (var kv in query)
        {
            if (kv.Value == null)
            {
                continue;
            }
            parts.Add($"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value)}");
        }

        return parts.Count == 0 ? path : path + "?" + string.Join("&", parts);
    }

    private static string? GetRetryAfter(HttpResponseMessage response)
    {
        return response.Headers.TryGetValues("Retry-After", out var values) ? values.FirstOrDefault() : null;
    }

    private static (string Detail, string? Code) ExtractError(string body)
    {
        if (!string.IsNullOrEmpty(body))
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("error", out var errorEl) &&
                        errorEl.ValueKind == JsonValueKind.Object)
                    {
                        string? code = null;
                        if (errorEl.TryGetProperty("code", out var codeEl) &&
                            codeEl.ValueKind == JsonValueKind.String)
                        {
                            code = codeEl.GetString();
                        }

                        if (errorEl.TryGetProperty("message", out var msgEl) &&
                            msgEl.ValueKind == JsonValueKind.String)
                        {
                            return (msgEl.GetString() ?? "unknown error", code);
                        }

                        if (code != null)
                        {
                            return (code, code);
                        }
                    }

                    if (root.TryGetProperty("detail", out var detailEl) &&
                        detailEl.ValueKind == JsonValueKind.String)
                    {
                        return (detailEl.GetString() ?? "unknown error", null);
                    }
                }
            }
            catch (JsonException)
            {
                // fall through and return the raw body below
            }
        }

        if (string.IsNullOrEmpty(body))
        {
            return ("unknown error", null);
        }

        return (body.Length > 500 ? body[..500] : body, null);
    }

    private static AiUtilsException ClassifyError(int statusCode, string detail, string? retryAfter, string? code)
    {
        AiUtilsException exception = statusCode switch
        {
            401 => new AuthenticationException(detail),
            402 => new InsufficientDtException(detail),
            403 => new ForbiddenException(detail),
            429 => new RateLimitException(detail, retryAfter),
            502 or 503 => new ProviderException(detail, statusCode),
            _ => new ApiException(detail, statusCode),
        };
        exception.Code = code;
        return exception;
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _httpClient.Dispose();
        }
    }
}
