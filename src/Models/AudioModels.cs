using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

/// <summary>
/// Request body for POST /v1/audio/transcriptions. The gateway's
/// <c>AudioTranscriptionRequest</c> (routes.py) is a JSON body — NOT multipart —
/// carrying an <c>audio_url</c> that must be a data URI
/// (<c>data:audio/...;base64,...</c>) or a public https URL. The portal's
/// internal FAL SpeechService rejects local filesystem paths.
/// </summary>
public sealed class AudioTranscriptionRequest
{
    /// <summary>The FAL speech-to-text model id, e.g. <c>fal/whisper</c>.</summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Data URI (<c>data:audio/...;base64,...</c>) or public https URL of the
    /// audio to transcribe. Local paths are rejected by the server.
    /// </summary>
    [JsonPropertyName("audio_url")]
    public string AudioUrl { get; set; } = string.Empty;

    /// <summary>Optional ISO-639-1/BCP-47 language hint (max 16 chars).</summary>
    [JsonPropertyName("language")]
    public string? Language { get; set; }

    /// <summary>Optional prompt/context to guide the transcription (max 500 chars).</summary>
    [JsonPropertyName("prompt")]
    public string? Prompt { get; set; }

    /// <summary>Timeout in seconds for the upstream provider call (10..600, default 300).</summary>
    [JsonPropertyName("timeout")]
    public int Timeout { get; set; } = 300;
}

/// <summary>Response from POST /v1/audio/transcriptions.</summary>
public sealed class AudioTranscriptionResponse
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("object")]
    public string? Object { get; set; }

    /// <summary>The transcribed text.</summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("model")]
    public string? Model { get; set; }

    /// <summary>DT actually consumed (billed at the gateway).</summary>
    [JsonPropertyName("dt_consumed")]
    public double DtConsumed { get; set; }

    /// <summary>Unix timestamp of the response.</summary>
    [JsonPropertyName("created_at")]
    public double CreatedAt { get; set; }
}
