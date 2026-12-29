using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the webhooks API.</summary>
public sealed class Webhooks
{
    private readonly HttpTransport _transport;

    internal Webhooks(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Fetches the current webhook configuration.</summary>
    public Task<WebhookConfig> GetConfigAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<WebhookConfig>(HttpMethod.Get, "/v1/webhooks/config", null, cancellationToken);
    }

    /// <summary>Creates or replaces the webhook configuration.</summary>
    public Task<WebhookConfig> SetConfigAsync(SetWebhookRequest request, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<WebhookConfig>(HttpMethod.Post, "/v1/webhooks/config", request, cancellationToken);
    }

    /// <summary>Removes the webhook configuration.</summary>
    public Task DeleteConfigAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync(HttpMethod.Delete, "/v1/webhooks/config", null, cancellationToken);
    }

    /// <summary>Lists webhook deliveries, optionally auto-paginating through all pages.</summary>
    public async Task<WebhookDeliveryList> ListDeliveriesAsync(DeliveryParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>();
        if (parameters != null)
        {
            if (parameters.Limit is > 0) query["limit"] = parameters.Limit.Value.ToString();
            if (!string.IsNullOrEmpty(parameters.After)) query["after"] = parameters.After;
        }

        var result = await _transport
            .GetWithQueryAsync<WebhookDeliveryList>("/v1/webhooks/deliveries", query, cancellationToken)
            .ConfigureAwait(false);

        if (parameters is { AutoPaginate: true })
        {
            var all = new List<WebhookDelivery>(result.Deliveries);
            var hasMore = result.HasMore;
            while (hasMore && all.Count > 0)
            {
                var cursor = all[^1].CreatedAt;
                var pageQuery = new Dictionary<string, string?>();
                if (parameters.Limit is > 0) pageQuery["limit"] = parameters.Limit.Value.ToString();
                pageQuery["after"] = cursor;

                var page = await _transport
                    .GetWithQueryAsync<WebhookDeliveryList>("/v1/webhooks/deliveries", pageQuery, cancellationToken)
                    .ConfigureAwait(false);

                if (page.Deliveries.Count == 0)
                {
                    break;
                }

                all.AddRange(page.Deliveries);
                hasMore = page.HasMore;
            }

            result.Deliveries = all;
            result.HasMore = false;
        }

        return result;
    }
}
