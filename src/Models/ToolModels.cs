using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class ToolInfo
{
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

public sealed class ToolGenre
{
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("tools")]
    public List<ToolInfo> Tools { get; set; } = new();
}

internal sealed class ToolGenreListResponse
{
    [JsonPropertyName("genres")]
    public List<ToolGenre> Genres { get; set; } = new();
}

public sealed class ToolExecutionResult
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("generation_id")]
    public string? GenerationId { get; set; }

    [JsonPropertyName("output")]
    public Dictionary<string, object?>? Output { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}
