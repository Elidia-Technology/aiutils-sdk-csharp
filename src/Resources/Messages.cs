using System.Runtime.CompilerServices;
using System.Text.Json;
using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the Anthropic Messages API.</summary>
public sealed class Messages
{
    private readonly HttpTransport _transport;

    internal Messages(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>
    /// Creates an Anthropic message (POST /v1/messages, non-streaming) and returns
    /// the full <see cref="Message"/> response. <c>max_tokens</c> is required by the
    /// Anthropic shape — a request without it is rejected by the gateway.
    /// </summary>
    public Task<Message> CreateAsync(MessageRequest request, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<Message>(HttpMethod.Post, "/v1/messages", request, cancellationToken);
    }

    /// <summary>
    /// Streams an Anthropic message via the SSE event sequence
    /// (<c>message_start</c>, <c>content_block_start</c>, one or more
    /// <c>content_block_delta</c>, <c>content_block_stop</c>, <c>message_delta</c>,
    /// <c>message_stop</c>). Enumerate the result with <c>await foreach</c>. Each
    /// event's <see cref="MessageStreamEvent.Event"/> is derived from the payload's
    /// <c>type</c> field (the gateway includes it on every data line).
    /// </summary>
    public async IAsyncEnumerable<MessageStreamEvent> StreamAsync(
        MessageRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        request.Stream = true;
        var response = await _transport
            .SendStreamAsync(HttpMethod.Post, "/v1/messages/stream", request, cancellationToken)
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

                if (string.IsNullOrEmpty(evt.Data))
                {
                    continue;
                }

                Dictionary<string, object?>? parsed;
                try
                {
                    parsed = JsonSerializer.Deserialize<Dictionary<string, object?>>(evt.Data, JsonDefaults.Options);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (parsed == null)
                {
                    continue;
                }

                // The Anthropic gateway includes "type" on every SSE data payload,
                // so the event name can be read straight from the payload (mirrors
                // the Python SDK's `event_name or data.get("type", "")` fallback).
                var name = parsed.TryGetValue("type", out var typeValue) ? typeValue as string : null;
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }

                yield return new MessageStreamEvent { Event = name, Data = parsed };
            }
        }
    }
}
