using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the tools API.</summary>
public sealed class Tools
{
    private readonly HttpTransport _transport;

    internal Tools(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Lists all tool genres available on the platform.</summary>
    public async Task<List<ToolGenre>> GenresAsync(CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<ToolGenreListResponse>(HttpMethod.Get, "/v1/tools/genres", null, cancellationToken)
            .ConfigureAwait(false);
        return result.Genres;
    }

    /// <summary>Runs a tool by slug with the given inputs.</summary>
    public Task<ToolExecutionResult> ExecuteAsync(
        string toolSlug, Dictionary<string, object?>? inputs, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?> { ["inputs"] = inputs ?? new Dictionary<string, object?>() };
        return _transport.SendAsync<ToolExecutionResult>(HttpMethod.Post, $"/v1/tools/{toolSlug}/execute", body, cancellationToken);
    }
}
