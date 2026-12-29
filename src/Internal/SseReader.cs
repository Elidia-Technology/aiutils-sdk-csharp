using System.Text;

namespace AiUtils.Sdk.Internal;

/// <summary>A single parsed server-sent event.</summary>
internal sealed class SseEvent
{
    public string? Data { get; init; }
    public bool Done { get; init; }
}

/// <summary>
/// Reads newline-delimited server-sent events from an HTTP response stream.
/// Not part of the public API surface.
/// </summary>
internal sealed class SseReader : IDisposable, IAsyncDisposable
{
    private readonly HttpResponseMessage _response;
    private readonly Stream _stream;
    private readonly StreamReader _reader;

    public SseReader(HttpResponseMessage response, Stream stream)
    {
        _response = response;
        _stream = stream;
        _reader = new StreamReader(stream, Encoding.UTF8);
    }

    /// <summary>Returns the next SSE event, or <c>null</c> when the stream has ended.</summary>
    public async Task<SseEvent?> NextAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = await _reader.ReadLineAsync().ConfigureAwait(false);
            if (line == null)
            {
                return null;
            }

            if (line.Length == 0 || line.StartsWith(":", StringComparison.Ordinal))
            {
                continue;
            }

            if (line.StartsWith("data: ", StringComparison.Ordinal))
            {
                var data = line[6..];
                return data == "[DONE]" ? new SseEvent { Done = true } : new SseEvent { Data = data };
            }
        }
    }

    public void Dispose()
    {
        _reader.Dispose();
        _stream.Dispose();
        _response.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        Dispose();
        return ValueTask.CompletedTask;
    }
}
