using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class WebhookConfig
{
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("events")]
    public List<string>? Events { get; set; }

    [JsonPropertyName("secret")]
    public string? Secret { get; set; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; }
}

public sealed class SetWebhookRequest
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("events")]
    public List<string>? Events { get; set; }

    [JsonPropertyName("secret")]
    public string? Secret { get; set; }
}

public sealed class WebhookDelivery
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("event")]
    public string? Event { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("response_code")]
    public int? ResponseCode { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }

    [JsonPropertyName("generation_id")]
    public string? GenerationId { get; set; }
}

public sealed class WebhookDeliveryList
{
    [JsonPropertyName("deliveries")]
    public List<WebhookDelivery> Deliveries { get; set; } = new();

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }
}

/// <summary>Pagination controls for listing webhook deliveries.</summary>
public sealed class DeliveryParams
{
    public int? Limit { get; set; }
    public string? After { get; set; }

    /// <summary>When <c>true</c>, walks every page and returns the full accumulated delivery list.</summary>
    public bool AutoPaginate { get; set; }
}
