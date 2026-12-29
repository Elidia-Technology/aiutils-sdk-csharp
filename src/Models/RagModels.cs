using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

/// <summary>A named collection of ingested documents with counts.</summary>
public sealed class RagCollection
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("kind")]
    public string Kind { get; set; } = "user";

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("dimension")]
    public int? Dimension { get; set; }

    [JsonPropertyName("embedding_model")]
    public string? EmbeddingModel { get; set; }

    [JsonPropertyName("document_count")]
    public long DocumentCount { get; set; }

    [JsonPropertyName("chunk_count")]
    public long ChunkCount { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

/// <summary>One ingested document.</summary>
public sealed class RagDocument
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("collection")]
    public string? Collection { get; set; }

    [JsonPropertyName("source_type")]
    public string SourceType { get; set; } = "text";

    [JsonPropertyName("source_ref")]
    public string? SourceRef { get; set; }

    [JsonPropertyName("chunk_count")]
    public long ChunkCount { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

/// <summary>The outcome of ingesting content into a collection.</summary>
public sealed class RagIngestResult
{
    [JsonPropertyName("document_id")]
    public string DocumentId { get; set; } = string.Empty;

    [JsonPropertyName("collection")]
    public string Collection { get; set; } = string.Empty;

    [JsonPropertyName("chunks")]
    public long Chunks { get; set; }

    /// <summary>True when identical content was already present, so nothing was re-embedded.</summary>
    [JsonPropertyName("skipped")]
    public bool Skipped { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}

/// <summary>
/// One matching chunk. <see cref="Score"/> blends semantic and keyword
/// relevance; <see cref="RerankScore"/> is present only when a rerank was
/// requested.
/// </summary>
public sealed class RagHit
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    [JsonPropertyName("score")]
    public double Score { get; set; }

    [JsonPropertyName("semantic_score")]
    public double? SemanticScore { get; set; }

    [JsonPropertyName("keyword_score")]
    public double? KeywordScore { get; set; }

    [JsonPropertyName("rerank_score")]
    public double? RerankScore { get; set; }

    [JsonPropertyName("collection")]
    public string? Collection { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("source_ref")]
    public string? SourceRef { get; set; }

    [JsonPropertyName("chunk_index")]
    public long? ChunkIndex { get; set; }

    [JsonPropertyName("document_id")]
    public string? DocumentId { get; set; }
}

internal sealed class RagCollectionListResponse
{
    [JsonPropertyName("collections")]
    public List<RagCollection>? Collections { get; set; }
}

internal sealed class RagSearchResponse
{
    [JsonPropertyName("results")]
    public List<RagHit>? Results { get; set; }
}

internal sealed class RagDocumentListResponse
{
    [JsonPropertyName("documents")]
    public List<RagDocument>? Documents { get; set; }
}

internal sealed class RagCorporaResponse
{
    [JsonPropertyName("corpora")]
    public List<Dictionary<string, object?>>? Corpora { get; set; }
}
