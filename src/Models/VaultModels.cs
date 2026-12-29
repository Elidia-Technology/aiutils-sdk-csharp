using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

/// <summary>
/// The vault subscription, as returned by the vault endpoints. The different
/// endpoints return different subsets of these fields, so every field is
/// nullable and populated only when the response carried it.
/// </summary>
public sealed class VaultModel
{
    /// <summary>The vault row id (GET /v1/vault).</summary>
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    /// <summary>The vault id (subscribe/change-tier/resume responses).</summary>
    [JsonPropertyName("vault_id")]
    public string? VaultId { get; set; }

    [JsonPropertyName("tier")]
    public string? Tier { get; set; }

    [JsonPropertyName("capacity_bytes")]
    public long? CapacityBytes { get; set; }

    [JsonPropertyName("bytes_used")]
    public long? BytesUsed { get; set; }

    [JsonPropertyName("bytes_available")]
    public long? BytesAvailable { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("monthly_dt")]
    public long? MonthlyDt { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("current_period_start")]
    public string? CurrentPeriodStart { get; set; }

    [JsonPropertyName("current_period_end")]
    public string? CurrentPeriodEnd { get; set; }

    [JsonPropertyName("dt_charged")]
    public long? DtCharged { get; set; }

    [JsonPropertyName("previous_tier")]
    public string? PreviousTier { get; set; }

    [JsonPropertyName("change")]
    public string? Change { get; set; }

    [JsonPropertyName("cancel_at_period_end")]
    public bool? CancelAtPeriodEnd { get; set; }

    [JsonPropertyName("active_until")]
    public string? ActiveUntil { get; set; }

    [JsonPropertyName("note")]
    public string? Note { get; set; }
}

internal sealed class VaultEnvelope
{
    [JsonPropertyName("vault")]
    public VaultModel? Vault { get; set; }
}

internal sealed class VaultTiersResponse
{
    [JsonPropertyName("tiers")]
    public List<Dictionary<string, object?>>? Tiers { get; set; }
}

internal sealed class VaultChargesResponse
{
    [JsonPropertyName("charges")]
    public List<Dictionary<string, object?>>? Charges { get; set; }
}
