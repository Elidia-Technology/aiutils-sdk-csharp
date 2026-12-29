using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class UsageRequestEntry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("endpoint")]
    public string? Endpoint { get; set; }

    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("dt_consumed")]
    public double DtConsumed { get; set; }

    [JsonPropertyName("tokens_input")]
    public int TokensInput { get; set; }

    [JsonPropertyName("tokens_output")]
    public int TokensOutput { get; set; }

    [JsonPropertyName("latency_ms")]
    public int LatencyMs { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }

    [JsonPropertyName("error_type")]
    public string? ErrorType { get; set; }
}

public sealed class UsageRequestList
{
    [JsonPropertyName("requests")]
    public List<UsageRequestEntry> Requests { get; set; } = new();

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }
}

public sealed class KeyUsage
{
    [JsonPropertyName("key_id")]
    public string KeyId { get; set; } = string.Empty;

    [JsonPropertyName("prefix")]
    public string? Prefix { get; set; }

    [JsonPropertyName("request_count")]
    public int RequestCount { get; set; }

    [JsonPropertyName("dt_consumed")]
    public double DtConsumed { get; set; }

    [JsonPropertyName("tokens_total")]
    public int TokensTotal { get; set; }

    [JsonPropertyName("errors")]
    public int Errors { get; set; }

    [JsonPropertyName("last_used")]
    public string? LastUsed { get; set; }
}

public sealed class KeyUsageReport
{
    [JsonPropertyName("keys")]
    public List<KeyUsage> Keys { get; set; } = new();

    [JsonPropertyName("period_days")]
    public int PeriodDays { get; set; }
}

/// <summary>Filters for the API request log returned by <c>Usage.RequestsAsync</c>.</summary>
public sealed class UsageRequestParams
{
    public int? Limit { get; set; }
    public string? Model { get; set; }
    public string? Status { get; set; }
    public string? After { get; set; }
}
