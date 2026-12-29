using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the batch API.</summary>
public sealed class Batch
{
    private readonly HttpTransport _transport;

    internal Batch(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Submits a batch of requests for asynchronous processing.</summary>
    public Task<BatchResponse> CreateAsync(IEnumerable<BatchRequestItem> requests, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?> { ["requests"] = requests.ToList() };
        return _transport.SendAsync<BatchResponse>(HttpMethod.Post, "/v1/batch", body, cancellationToken);
    }

    /// <summary>Fetches the current status and results of a batch.</summary>
    public Task<BatchResponse> StatusAsync(string batchId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<BatchResponse>(HttpMethod.Get, $"/v1/batch/{batchId}", null, cancellationToken);
    }
}
