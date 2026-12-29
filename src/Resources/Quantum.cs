using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the quantum computing API (backends, circuits, QUBO annealing).</summary>
public sealed class Quantum
{
    private readonly HttpTransport _transport;

    internal Quantum(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Lists quantum backends with real availability and billing model.</summary>
    public Task<QuantumBackendsResponse> BackendsAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<QuantumBackendsResponse>(
            HttpMethod.Get, "/v1/quantum/backends", null, cancellationToken);
    }

    /// <summary>
    /// Runs a portable circuit on the chosen backend. Each gate is
    /// <c>{ type, targets }</c>; <c>rx</c>/<c>ry</c>/<c>rz</c>/<c>zz</c> carry an
    /// <c>angle</c>, and <c>cx</c>/<c>zz</c> take two targets <c>[control, target]</c>.
    /// Throws <see cref="Exceptions.ApiException"/> on a malformed gate (HTTP 422) or
    /// <see cref="Exceptions.ProviderException"/> on an unavailable backend (HTTP 503).
    /// </summary>
    public Task<QuantumCircuitResponse> SubmitCircuitAsync(
        IReadOnlyList<QuantumGate> gates,
        int numQubits,
        string backend = "local",
        IReadOnlyList<int>? measurements = null,
        int shots = 1024,
        int seed = 0,
        CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["backend"] = backend,
            ["num_qubits"] = numQubits,
            ["gates"] = gates,
            ["measurements"] = measurements ?? new List<int>(),
            ["shots"] = shots,
            ["seed"] = seed,
        };
        return _transport.SendAsync<QuantumCircuitResponse>(
            HttpMethod.Post, "/v1/quantum/circuits", body, cancellationToken);
    }

    /// <summary>Fetches a submitted circuit job (status, counts, dt_consumed).</summary>
    public Task<QuantumCircuitJob> GetCircuitAsync(string jobId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<QuantumCircuitJob>(
            HttpMethod.Get, $"/v1/quantum/circuits/{jobId}", null, cancellationToken);
    }

    /// <summary>
    /// Solves a QUBO (min x^T Q x) on the QAOA engine. Only the <c>local</c> backend
    /// is supported — a non-<c>local</c> backend is rejected with 422.
    /// </summary>
    public Task<QuantumAnnealResponse> AnnealAsync(
        IReadOnlyList<IReadOnlyList<double>> qubo,
        string backend = "local",
        int p = 1,
        int topK = 1,
        CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["backend"] = backend,
            ["qubo"] = qubo,
            ["p"] = p,
            ["top_k"] = topK,
        };
        return _transport.SendAsync<QuantumAnnealResponse>(
            HttpMethod.Post, "/v1/quantum/anneal", body, cancellationToken);
    }
}
