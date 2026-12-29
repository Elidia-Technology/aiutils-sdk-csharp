using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class GenerationResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("output")]
    public Dictionary<string, object?>? Output { get; set; }

    [JsonPropertyName("download_urls")]
    public List<string>? DownloadUrls { get; set; }

    [JsonPropertyName("dt_consumed")]
    public double? DtConsumed { get; set; }

    [JsonPropertyName("dt_reserved")]
    public double? DtReserved { get; set; }

    [JsonPropertyName("error")]
    public GenerationError? Error { get; set; }

    [JsonPropertyName("webhook_url")]
    public string? WebhookUrl { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonPropertyName("completed_at")]
    public string? CompletedAt { get; set; }

    [JsonPropertyName("progress")]
    public int Progress { get; set; }

    [JsonPropertyName("step")]
    public string? Step { get; set; }
}

/// <summary>
/// Machine-readable failure reason. <see cref="Code"/> is a closed set:
/// provider_error, timeout, cancelled, not_found, invalid_request, internal.
/// </summary>
public sealed class GenerationError
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

public sealed class GenerationRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("parameters")]
    public Dictionary<string, object?> Parameters { get; set; } = new();

    [JsonPropertyName("wait_for_completion")]
    public bool WaitForCompletion { get; set; }

    [JsonPropertyName("timeout")]
    public int? Timeout { get; set; }

    [JsonPropertyName("webhook_url")]
    public string? WebhookUrl { get; set; }
}
