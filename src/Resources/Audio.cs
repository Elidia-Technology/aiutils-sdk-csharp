using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the audio transcription API (speech-to-text).</summary>
public sealed class Audio
{
    private readonly HttpTransport _transport;

    internal Audio(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>
    /// Transcribes speech to text via a FAL speech model and bills the
    /// developer's DT at the gateway. The request's <c>AudioUrl</c> must be a
    /// data URI or a public https URL — the server rejects local file paths.
    /// </summary>
    public Task<AudioTranscriptionResponse> TranscribeAsync(
        AudioTranscriptionRequest request, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<AudioTranscriptionResponse>(
            HttpMethod.Post, "/v1/audio/transcriptions", request, cancellationToken);
    }
}
