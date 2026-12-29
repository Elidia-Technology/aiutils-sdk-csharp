using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>
/// Retrieval-augmented generation — ingest documents into collections and search
/// them. Ingestion and search are free (embeddings run on AiUtils' own
/// hardware); search returns matching chunks, not a written answer.
/// </summary>
public sealed class Rag
{
    private readonly HttpTransport _transport;

    internal Rag(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>
    /// Creates a collection, or returns the existing one with that name.
    /// <c>kind</c> is one of <c>user</c>, <c>self_learning</c> or <c>admin</c>.
    /// </summary>
    public Task<RagCollection> CreateCollectionAsync(
        string name, string kind = "user", string? description = null,
        CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["name"] = name,
            ["kind"] = kind,
            ["description"] = description,
        };
        return _transport.SendAsync<RagCollection>(HttpMethod.Post, "/v1/rag/collections", body, cancellationToken);
    }

    /// <summary>Lists the developer's collections with document and chunk counts.</summary>
    public async Task<List<RagCollection>> ListCollectionsAsync(CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<RagCollectionListResponse>(HttpMethod.Get, "/v1/rag/collections", null, cancellationToken)
            .ConfigureAwait(false);
        return result.Collections ?? new List<RagCollection>();
    }

    /// <summary>Deletes a collection and everything in it. Not reversible.</summary>
    public Task<Dictionary<string, object?>> DeleteCollectionAsync(string name, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<Dictionary<string, object?>>(
            HttpMethod.Delete, $"/v1/rag/collections/{Uri.EscapeDataString(name)}", null, cancellationToken);
    }

    /// <summary>
    /// Chunks, embeds and stores <c>content</c> in a collection, creating the
    /// collection if needed. Re-ingesting identical content is a no-op and
    /// returns <see cref="RagIngestResult.Skipped"/> set to <c>true</c>.
    /// </summary>
    public Task<RagIngestResult> IngestAsync(
        string collection,
        string content,
        string? title = null,
        string sourceType = "text",
        string? sourceRef = null,
        string kind = "user",
        Dictionary<string, object?>? meta = null,
        CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["collection"] = collection,
            ["content"] = content,
            ["title"] = title,
            ["source_type"] = sourceType,
            ["source_ref"] = sourceRef,
            ["kind"] = kind,
            ["meta"] = meta,
        };
        return _transport.SendAsync<RagIngestResult>(HttpMethod.Post, "/v1/rag/ingest", body, cancellationToken);
    }

    /// <summary>
    /// Hybrid search — semantic similarity blended with keyword matching.
    /// Returns chunks, never a written answer.
    /// </summary>
    /// <param name="query">The search query.</param>
    /// <param name="collection">Omit to search all collections.</param>
    /// <param name="topK">How many chunks to return.</param>
    /// <param name="semanticWeight">1.0 is pure vector search, 0.0 pure keyword.</param>
    /// <param name="rerank">Reorders results with the cross-encoder.</param>
    /// <param name="includeSelfLearning">Include self-learning collections.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    public async Task<List<RagHit>> SearchAsync(
        string query,
        string? collection = null,
        int topK = 5,
        double semanticWeight = 0.7,
        bool rerank = false,
        bool includeSelfLearning = false,
        CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["query"] = query,
            ["collection"] = collection,
            ["top_k"] = topK,
            ["semantic_weight"] = semanticWeight,
            ["rerank"] = rerank,
            ["include_self_learning"] = includeSelfLearning,
        };
        var result = await _transport
            .SendAsync<RagSearchResponse>(HttpMethod.Post, "/v1/rag/search", body, cancellationToken)
            .ConfigureAwait(false);
        return result.Results ?? new List<RagHit>();
    }

    /// <summary>
    /// The platform's curated corpora, largest first. Each entry carries
    /// <c>name</c>, <c>family</c> and an approximate row count; <c>samples</c>
    /// adds a real excerpt from each.
    /// </summary>
    public async Task<List<Dictionary<string, object?>>> CorporaAsync(
        string? family = null, bool samples = false, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?> { ["samples"] = samples ? "true" : "false" };
        if (!string.IsNullOrEmpty(family)) query["family"] = family;

        var result = await _transport
            .GetWithQueryAsync<RagCorporaResponse>("/v1/rag/corpora", query, cancellationToken)
            .ConfigureAwait(false);
        return result.Corpora ?? new List<Dictionary<string, object?>>();
    }

    /// <summary>
    /// Semantic search across the named platform corpora. Returns the full
    /// response — <c>hits</c> sorted by cosine similarity, plus
    /// <c>returned_nothing</c> naming corpora that produced none.
    /// </summary>
    /// <param name="query">The search query.</param>
    /// <param name="corpora">Names from <see cref="CorporaAsync"/>. At most 8 per search.</param>
    /// <param name="topK">How many hits per corpus.</param>
    /// <param name="minSimilarity">Drop weak matches (around 0.5 is a reasonable floor).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    public Task<Dictionary<string, object?>> SearchCorporaAsync(
        string query,
        IReadOnlyList<string> corpora,
        int topK = 8,
        double minSimilarity = 0.0,
        CancellationToken cancellationToken = default)
    {
        if (corpora == null || corpora.Count == 0)
        {
            throw new ArgumentException(
                "Name at least one corpus — call CorporaAsync() to see what exists.",
                nameof(corpora));
        }

        var body = new Dictionary<string, object?>
        {
            ["query"] = query,
            ["corpora"] = corpora.ToList(),
            ["top_k"] = topK,
            ["min_similarity"] = minSimilarity,
        };
        return _transport.SendAsync<Dictionary<string, object?>>(
            HttpMethod.Post, "/v1/rag/corpora/search", body, cancellationToken);
    }

    /// <summary>Lists ingested documents, optionally within one collection.</summary>
    public async Task<List<RagDocument>> ListDocumentsAsync(
        string? collection = null, CancellationToken cancellationToken = default)
    {
        Dictionary<string, string?>? query = null;
        if (!string.IsNullOrEmpty(collection))
        {
            query = new Dictionary<string, string?> { ["collection"] = collection };
        }

        var result = await _transport
            .GetWithQueryAsync<RagDocumentListResponse>("/v1/rag/documents", query, cancellationToken)
            .ConfigureAwait(false);
        return result.Documents ?? new List<RagDocument>();
    }

    /// <summary>Deletes one document and its chunks.</summary>
    public Task<Dictionary<string, object?>> DeleteDocumentAsync(
        string documentId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<Dictionary<string, object?>>(
            HttpMethod.Delete, $"/v1/rag/documents/{Uri.EscapeDataString(documentId)}", null, cancellationToken);
    }
}
