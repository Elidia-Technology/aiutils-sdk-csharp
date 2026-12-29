using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class BillingPack
{
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("dt_amount")]
    public int DtAmount { get; set; }

    [JsonPropertyName("bonus_dt")]
    public int BonusDt { get; set; }

    [JsonPropertyName("total_dt")]
    public int TotalDt { get; set; }

    [JsonPropertyName("price_usd")]
    public double PriceUsd { get; set; }

    [JsonPropertyName("price_inr")]
    public double PriceInr { get; set; }

    [JsonPropertyName("gst_inr")]
    public double GstInr { get; set; }

    [JsonPropertyName("total_inr")]
    public double TotalInr { get; set; }

    [JsonPropertyName("bonus_pct")]
    public int BonusPct { get; set; }
}

internal sealed class PackListResponse
{
    [JsonPropertyName("packs")]
    public List<BillingPack> Packs { get; set; } = new();
}

public sealed class CheckoutResponse
{
    [JsonPropertyName("checkout_url")]
    public string? CheckoutUrl { get; set; }

    [JsonPropertyName("order_id")]
    public string? OrderId { get; set; }

    [JsonPropertyName("session_id")]
    public string? SessionId { get; set; }

    [JsonPropertyName("pack_slug")]
    public string? PackSlug { get; set; }

    [JsonPropertyName("amount_inr")]
    public double AmountInr { get; set; }

    [JsonPropertyName("dt_amount")]
    public int DtAmount { get; set; }
}

/// <summary>
/// Response from POST /v1/billing/checkout/reconcile — re-verifies the caller's
/// recent (last 7 days) pending Cashfree checkout orders, each in its own
/// savepoint so one failure cannot roll back another order's credit.
/// </summary>
public sealed class ReconcileResponse
{
    /// <summary>Number of pending orders that were checked.</summary>
    [JsonPropertyName("checked")]
    public int Checked { get; set; }

    /// <summary>Gateway order ids that transitioned to completed during this call.</summary>
    [JsonPropertyName("completed")]
    public List<string> Completed { get; set; } = new();

    /// <summary>Total DT credited across the completed orders.</summary>
    [JsonPropertyName("dt_credited")]
    public int DtCredited { get; set; }
}
