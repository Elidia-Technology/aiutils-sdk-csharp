using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the embeddings API.</summary>
public sealed class Embeddings
{
    private readonly HttpTransport _transport;

    internal Embeddings(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Generates embeddings for the given input.</summary>
    public Task<EmbeddingResponse> CreateAsync(EmbeddingRequest request, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<EmbeddingResponse>(HttpMethod.Post, "/v1/embeddings", request, cancellationToken);
    }
}
