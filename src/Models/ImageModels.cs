using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class ImageData
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public sealed class ImageResponse
{
    [JsonPropertyName("created")]
    public long Created { get; set; }

    [JsonPropertyName("data")]
    public List<ImageData> Data { get; set; } = new();
}

public sealed class ImageRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = string.Empty;

    [JsonPropertyName("n")]
    public int? N { get; set; }

    [JsonPropertyName("size")]
    public string? Size { get; set; }
}
