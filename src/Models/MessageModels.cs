using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

/// <summary>
/// A single Anthropic content block. In requests and responses, text blocks use
/// <c>{"type":"text","text":"..."}</c>. Non-text blocks (image, tool_use, …) are
/// passed through by the gateway adapter layer but are not surfaced as typed
/// members here.
/// </summary>
public sealed class MessageContentBlock
{
    /// <summary>The block type, e.g. <c>text</c>.</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    /// <summary>The block text (for <c>type == "text"</c>).</summary>
    [JsonPropertyName("text")]
    public string? Text { get; set; }
}

/// <summary>
/// One Anthropic message in a request. <see cref="Content"/> is a string or a
/// list of <see cref="MessageContentBlock"/> blocks — the Anthropic wire format.
/// </summary>
public sealed class MessageParam
{
    /// <summary>The role: <c>user</c> or <c>assistant</c>.</summary>
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// The message content: a plain string or a list of
    /// <see cref="MessageContentBlock"/> objects (e.g.
    /// <c>new List&lt;MessageContentBlock&gt; { new() { Type = "text", Text = "Hi" } }</c>).
    /// </summary>
    [JsonPropertyName("content")]
    public object? Content { get; set; }
}

/// <summary>Token usage reported by an Anthropic Message response.</summary>
public sealed class MessageUsage
{
    [JsonPropertyName("input_tokens")]
    public int InputTokens { get; set; }

    [JsonPropertyName("output_tokens")]
    public int OutputTokens { get; set; }
}

/// <summary>
/// An Anthropic Messages API response (non-streaming). The wire shape mirrors the
/// Anthropic Message object: <c>content</c> is a list of blocks and token counts
/// live under <c>usage</c>.
/// </summary>
public sealed class Message
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = "message";

    [JsonPropertyName("role")]
    public string Role { get; set; } = "assistant";

    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("content")]
    public List<MessageContentBlock> Content { get; set; } = new();

    [JsonPropertyName("stop_reason")]
    public string? StopReason { get; set; }

    [JsonPropertyName("stop_sequence")]
    public string? StopSequence { get; set; }

    [JsonPropertyName("usage")]
    public MessageUsage Usage { get; set; } = new();
}

/// <summary>
/// Request body for POST /v1/messages and POST /v1/messages/stream. Mirrors the
/// Anthropic Messages shape: <c>max_tokens</c> is required (the gateway rejects a
/// missing value), <c>system</c> is a top-level field, and message <c>content</c>
/// is a string or a list of content blocks.
/// </summary>
public sealed class MessageRequest
{
    /// <summary>The model id, e.g. <c>claude-haiku-4-5</c> or a gateway slug.</summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    /// <summary>Maximum output tokens (required by the Anthropic shape).</summary>
    [JsonPropertyName("max_tokens")]
    public int MaxTokens { get; set; }

    /// <summary>The Anthropic-style message list.</summary>
    [JsonPropertyName("messages")]
    public List<MessageParam> Messages { get; set; } = new();

    /// <summary>Top-level system prompt (Anthropic places it outside the messages).</summary>
    [JsonPropertyName("system")]
    public string? System { get; set; }

    [JsonPropertyName("temperature")]
    public double? Temperature { get; set; }

    [JsonPropertyName("top_p")]
    public double? TopP { get; set; }

    [JsonPropertyName("top_k")]
    public int? TopK { get; set; }

    /// <summary>Sequences that end generation.</summary>
    [JsonPropertyName("stop_sequences")]
    public List<string>? StopSequences { get; set; }

    /// <summary>Set to <c>true</c> by <see cref="Resources.Messages.StreamAsync"/>.</summary>
    [JsonPropertyName("stream")]
    public bool Stream { get; set; }
}

/// <summary>
/// A single Anthropic SSE event yielded by
/// <see cref="Resources.Messages.StreamAsync"/>. <see cref="Event"/> is the SSE
/// event name (<c>message_start</c>, <c>content_block_start</c>,
/// <c>content_block_delta</c>, <c>content_block_stop</c>, <c>message_delta</c>,
/// <c>message_stop</c>) and <see cref="Data"/> is the parsed JSON payload.
/// </summary>
public sealed class MessageStreamEvent
{
    /// <summary>The Anthropic SSE event name.</summary>
    public string Event { get; init; } = string.Empty;

    /// <summary>The parsed JSON payload for the event (e.g. <c>delta.text</c>).</summary>
    public Dictionary<string, object?> Data { get; init; } = new();
}
