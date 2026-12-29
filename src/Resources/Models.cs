using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the model catalog and pricing APIs.</summary>
public sealed class Models
{
    private readonly HttpTransport _transport;

    internal Models(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns available models, optionally filtered and paginated.</summary>
    public Task<ModelListResponse> ListAsync(ModelListParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>();
        if (parameters != null)
        {
            if (!string.IsNullOrEmpty(parameters.Category)) query["category"] = parameters.Category;
            if (!string.IsNullOrEmpty(parameters.Vendor)) query["vendor"] = parameters.Vendor;
            if (!string.IsNullOrEmpty(parameters.Search)) query["search"] = parameters.Search;
            if (parameters.Page.HasValue) query["page"] = parameters.Page.Value.ToString();
            if (parameters.PageSize.HasValue) query["page_size"] = parameters.PageSize.Value.ToString();
        }

        return _transport.GetWithQueryAsync<ModelListResponse>("/v1/models", query, cancellationToken);
    }

    /// <summary>Returns detailed information, including input/output schema, for a single model.</summary>
    public Task<ModelDetailResponse> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<ModelDetailResponse>(HttpMethod.Get, $"/v1/models/{id}", null, cancellationToken);
    }

    /// <summary>Estimates the DT/USD cost of running a model with the given parameters.</summary>
    public Task<PricingEstimate> PricingAsync(
        string model, Dictionary<string, object?>? parameters, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["model"] = model,
            ["parameters"] = parameters ?? new Dictionary<string, object?>(),
        };
        return _transport.SendAsync<PricingEstimate>(HttpMethod.Post, "/v1/pricing/estimate", body, cancellationToken);
    }

    /// <summary>Returns the per-unit catalog price card for one model from
    /// GET /v1/models/{model_id}/pricing. Unlike PricingAsync, this reads the
    /// model's catalog pricing directly and needs no request parameters.</summary>
    public Task<ModelCatalogPricing> GetPricingAsync(string modelId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<ModelCatalogPricing>(HttpMethod.Get, $"/v1/models/{modelId}/pricing", null, cancellationToken);
    }
}
