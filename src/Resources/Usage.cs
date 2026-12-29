using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the usage and analytics API.</summary>
public sealed class Usage
{
    private readonly HttpTransport _transport;

    internal Usage(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns a page of individual API request log entries.</summary>
    public Task<UsageRequestList> RequestsAsync(UsageRequestParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>();
        if (parameters != null)
        {
            if (parameters.Limit.HasValue) query["limit"] = parameters.Limit.Value.ToString();
            if (!string.IsNullOrEmpty(parameters.Model)) query["model"] = parameters.Model;
            if (!string.IsNullOrEmpty(parameters.Status)) query["status"] = parameters.Status;
            if (!string.IsNullOrEmpty(parameters.After)) query["after"] = parameters.After;
        }
        return _transport.GetWithQueryAsync<UsageRequestList>("/v1/usage/requests", query, cancellationToken);
    }

    /// <summary>Returns per-key usage totals over the given number of days.</summary>
    public Task<KeyUsageReport> ByKeyAsync(int days = 30, CancellationToken cancellationToken = default)
    {
        if (days <= 0) days = 30;
        var query = new Dictionary<string, string?> { ["days"] = days.ToString() };
        return _transport.GetWithQueryAsync<KeyUsageReport>("/v1/usage/by-key", query, cancellationToken);
    }

    /// <summary>Returns daily usage analytics.</summary>
    public Task<Dictionary<string, object?>> AnalyticsDailyAsync(int days = 30, CancellationToken cancellationToken = default)
    {
        if (days <= 0) days = 30;
        var query = new Dictionary<string, string?> { ["days"] = days.ToString() };
        return _transport.GetWithQueryAsync<Dictionary<string, object?>>("/v1/usage/analytics/daily", query, cancellationToken);
    }

    /// <summary>Returns usage analytics grouped by model.</summary>
    public Task<Dictionary<string, object?>> AnalyticsByModelAsync(int days = 30, CancellationToken cancellationToken = default)
    {
        if (days <= 0) days = 30;
        var query = new Dictionary<string, string?> { ["days"] = days.ToString() };
        return _transport.GetWithQueryAsync<Dictionary<string, object?>>("/v1/usage/analytics/by-model", query, cancellationToken);
    }

    /// <summary>Returns usage analytics grouped by provider.</summary>
    public Task<Dictionary<string, object?>> AnalyticsByProviderAsync(int days = 30, CancellationToken cancellationToken = default)
    {
        if (days <= 0) days = 30;
        var query = new Dictionary<string, string?> { ["days"] = days.ToString() };
        return _transport.GetWithQueryAsync<Dictionary<string, object?>>("/v1/usage/analytics/by-provider", query, cancellationToken);
    }

    /// <summary>Returns the top endpoints by usage.</summary>
    public Task<Dictionary<string, object?>> AnalyticsTopEndpointsAsync(int days = 30, int limit = 10, CancellationToken cancellationToken = default)
    {
        if (days <= 0) days = 30;
        if (limit <= 0) limit = 10;
        var query = new Dictionary<string, string?> { ["days"] = days.ToString(), ["limit"] = limit.ToString() };
        return _transport.GetWithQueryAsync<Dictionary<string, object?>>("/v1/usage/analytics/top-endpoints", query, cancellationToken);
    }
}
