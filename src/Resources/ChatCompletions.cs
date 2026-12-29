using System.Runtime.CompilerServices;
using System.Text.Json;
using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the chat completions API.</summary>
public sealed class ChatCompletions
{
    private readonly HttpTransport _transport;

    internal ChatCompletions(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>
    /// Sends a chat completion request and returns the full response.
    /// <paramref name="request"/>.<see cref="ChatRequest.Stream"/> must remain <c>false</c>: the gateway
    /// answers POST /v1/chat/completions with SSE when <c>Stream</c> is <c>true</c>, while this method
    /// parses a single JSON reply. Use <see cref="StreamAsync"/> instead for streaming.
    /// </summary>
    public Task<ChatResponse> CreateAsync(ChatRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Stream)
        {
            throw new ArgumentException(
                "CreateAsync does not support streaming: the gateway answers POST /v1/chat/completions "
                + "with SSE when Stream is true, and CreateAsync parses a single JSON reply. "
                + "Use StreamAsync(...) instead.",
                nameof(request));
        }

        return _transport.SendAsync<ChatResponse>(HttpMethod.Post, "/v1/chat/completions", request, cancellationToken);
    }

    /// <summary>
    /// Sends a chat completion request and streams the response as SSE chunks.
    /// Enumerate the result with <c>await foreach</c>.
    /// </summary>
    public async IAsyncEnumerable<ChatStreamChunk> StreamAsync(
        ChatRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        request.Stream = true;
        var response = await _transport
            .SendStreamAsync(HttpMethod.Post, "/v1/chat/completions/stream", request, cancellationToken)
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

                ChatStreamChunk? chunk;
                try
                {
                    chunk = JsonSerializer.Deserialize<ChatStreamChunk>(evt.Data!, JsonDefaults.Options);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (chunk != null)
                {
                    yield return chunk;
                }
            }
        }
    }
}
