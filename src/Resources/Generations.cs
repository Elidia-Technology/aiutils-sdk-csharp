using System.Runtime.CompilerServices;
using System.Text.Json;
using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the async media generation API.</summary>
public sealed class Generations
{
    private const int DefaultGenerationTimeoutSeconds = 300;

    /// <summary>
    /// Reports whether a generation status is still in progress. The gateway
    /// vocabulary is "queued" / "running"; "processing" is the pre-E4 alias and
    /// is accepted so a client polling an older gateway keeps working.
    /// </summary>
    private static bool IsInflight(string? status) =>
        status is "queued" or "running" or "processing";

    private readonly HttpTransport _transport;

    internal Generations(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>
    /// Starts a generation and, if <see cref="GenerationRequest.WaitForCompletion"/> is set,
    /// polls until the generation reaches a terminal state ("completed", "failed",
    /// "timeout", "cancelled") or the timeout elapses.
    /// </summary>
    public async Task<GenerationResponse> CreateAsync(GenerationRequest request, CancellationToken cancellationToken = default)
    {
        var timeoutSeconds = request.Timeout is > 0 ? request.Timeout.Value : DefaultGenerationTimeoutSeconds;
        request.Timeout = timeoutSeconds;

        var result = await _transport
            .SendAsync<GenerationResponse>(HttpMethod.Post, "/v1/generations", request, cancellationToken)
            .ConfigureAwait(false);

        if (request.WaitForCompletion && IsInflight(result.Status))
        {
            var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);
            while (DateTime.UtcNow < deadline)
            {
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken).ConfigureAwait(false);

                result = await GetAsync(result.Id, cancellationToken).ConfigureAwait(false);
                if (!IsInflight(result.Status))
                {
                    break;
                }
            }
        }

        return result;
    }

    /// <summary>Fetches the current state of a generation by ID.</summary>
    public Task<GenerationResponse> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<GenerationResponse>(HttpMethod.Get, $"/v1/generations/{id}", null, cancellationToken);
    }

    /// <summary>Opens an SSE stream of progress events for a generation.</summary>
    public async IAsyncEnumerable<Dictionary<string, object?>> StreamAsync(
        string id,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await _transport
            .SendStreamAsync(HttpMethod.Get, $"/v1/generations/{id}/stream", null, cancellationToken)
            .ConfigureAwait(false);

        var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var reader = new SseReader(response, stream);
        await using (reader.ConfigureAwait(false))
        {
            while (true)
            {
                var evt = await reader.NextAsync(cancellationToken).ConfigureAwait(false);
                if (evt == null || evt.Done)
                {
                    yield break;
                }

                Dictionary<string, object?>? parsed;
                try
                {
                    parsed = JsonSerializer.Deserialize<Dictionary<string, object?>>(evt.Data!, JsonDefaults.Options);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (parsed != null)
                {
                    yield return parsed;
                }
            }
        }
    }
}
