using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class ModelPricing
{
    [JsonPropertyName("credits")]
    public double? Credits { get; set; }

    [JsonPropertyName("dt_cost")]
    public double? DtCost { get; set; }

    [JsonPropertyName("unit")]
    public string? Unit { get; set; }

    [JsonPropertyName("detail")]
    public string? Detail { get; set; }

    [JsonPropertyName("free")]
    public bool Free { get; set; }
}

public sealed class ModelCapabilities
{
    [JsonPropertyName("vision")]
    public bool Vision { get; set; }

    [JsonPropertyName("streaming")]
    public bool Streaming { get; set; }

    [JsonPropertyName("free")]
    public bool Free { get; set; }
}

public sealed class ModelInfo
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("source")]
    public string? Source { get; set; }

    [JsonPropertyName("vendor")]
    public string? Vendor { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("modality")]
    public string? Modality { get; set; }

    [JsonPropertyName("category")]
    public string? Category { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("thumbnail_url")]
    public string? ThumbnailUrl { get; set; }

    [JsonPropertyName("pricing")]
    public ModelPricing Pricing { get; set; } = new();

    [JsonPropertyName("capabilities")]
    public ModelCapabilities? Capabilities { get; set; }

    [JsonPropertyName("is_async")]
    public bool IsAsync { get; set; }
}

public sealed class ModelListResponse
{
    [JsonPropertyName("models")]
    public List<ModelInfo> Models { get; set; } = new();

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("page")]
    public int Page { get; set; }

    [JsonPropertyName("page_size")]
    public int PageSize { get; set; }
}

public sealed class ModelDetailResponse
{
    [JsonPropertyName("model")]
    public ModelInfo Model { get; set; } = new();

    [JsonPropertyName("input_schema")]
    public Dictionary<string, object?>? InputSchema { get; set; }

    [JsonPropertyName("output_schema")]
    public Dictionary<string, object?>? OutputSchema { get; set; }
}

public sealed class PricingBreakdown
{
    [JsonPropertyName("provider_cost_usd")]
    public double ProviderCostUsd { get; set; }

    [JsonPropertyName("platform_fee_usd")]
    public double PlatformFeeUsd { get; set; }

    [JsonPropertyName("platform_fee_pct")]
    public double PlatformFeePct { get; set; }
}

public sealed class PricingEstimate
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("estimated_dt")]
    public double EstimatedDt { get; set; }

    [JsonPropertyName("estimated_usd")]
    public double EstimatedUsd { get; set; }

    [JsonPropertyName("unit")]
    public string? Unit { get; set; }

    [JsonPropertyName("breakdown")]
    public PricingBreakdown? Breakdown { get; set; }
}

/// <summary>The response of GET /v1/models/{model_id}/pricing: the model's
/// per-unit catalog price card plus the current USD→DT conversion.</summary>
public sealed class ModelCatalogPricing
{
    [JsonPropertyName("model_id")]
    public string? ModelId { get; set; }

    [JsonPropertyName("pricing")]
    public ModelPricing Pricing { get; set; } = new();

    [JsonPropertyName("usd_to_dt")]
    public double UsdToDt { get; set; }
}

/// <summary>Filters and pagination for listing the model catalog.</summary>
public sealed class ModelListParams
{
    public string? Category { get; set; }
    public string? Vendor { get; set; }
    public string? Search { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}
