using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class BatchRequestItem
{
    [JsonPropertyName("method")]
    public string Method { get; set; } = string.Empty;

    [JsonPropertyName("path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("body")]
    public Dictionary<string, object?>? Body { get; set; }
}

public sealed class BatchResultItem
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("body")]
    public Dictionary<string, object?>? Body { get; set; }
}

public sealed class BatchResponse
{
    [JsonPropertyName("batch_id")]
    public string BatchId { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("results")]
    public List<BatchResultItem>? Results { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}
