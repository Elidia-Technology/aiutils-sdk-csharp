using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the DT wallet balance and transaction history.</summary>
public sealed class Wallet
{
    private readonly HttpTransport _transport;

    internal Wallet(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns the current wallet balance.</summary>
    public Task<WalletBalance> BalanceAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<WalletBalance>(HttpMethod.Get, "/v1/wallet/balance", null, cancellationToken);
    }

    /// <summary>
    /// Returns wallet transaction history. If <see cref="TransactionParams.AutoPaginate"/> is set,
    /// walks every page using the last transaction's <c>CreatedAt</c> as the cursor and returns the
    /// full accumulated list with <c>HasMore</c> set to <c>false</c>.
    /// </summary>
    public async Task<TransactionList> TransactionsAsync(TransactionParams? parameters = null, CancellationToken cancellationToken = default)
    {
        parameters ??= new TransactionParams();

        if (!parameters.AutoPaginate)
        {
            return await FetchTransactionsAsync(parameters.Limit, parameters.After, cancellationToken).ConfigureAwait(false);
        }

        var all = new List<Transaction>();
        var after = parameters.After;
        while (true)
        {
            var page = await FetchTransactionsAsync(parameters.Limit, after, cancellationToken).ConfigureAwait(false);
            all.AddRange(page.Transactions);
            if (!page.HasMore || page.Transactions.Count == 0)
            {
                break;
            }
            after = page.Transactions[^1].CreatedAt;
        }

        return new TransactionList { Transactions = all, HasMore = false };
    }

    private Task<TransactionList> FetchTransactionsAsync(int? limit, string? after, CancellationToken cancellationToken)
    {
        var query = new Dictionary<string, string?>();
        if (limit.HasValue && limit.Value != 0) query["limit"] = limit.Value.ToString();
        if (!string.IsNullOrEmpty(after)) query["after"] = after;
        return _transport.GetWithQueryAsync<TransactionList>("/v1/wallet/transactions", query, cancellationToken);
    }

    /// <summary>Configures the low-balance alert threshold in DT.</summary>
    public Task SetAlertThresholdAsync(int thresholdDt, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?> { ["threshold_dt"] = thresholdDt };
        return _transport.SendAsync(HttpMethod.Post, "/v1/wallet/alert-threshold", body, cancellationToken);
    }

    /// <summary>Estimates the DT/USD cost of running a model with the given parameters.</summary>
    public Task<PricingEstimate> EstimateCostAsync(
        string model, Dictionary<string, object?>? parameters, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["model"] = model,
            ["parameters"] = parameters ?? new Dictionary<string, object?>(),
        };
        return _transport.SendAsync<PricingEstimate>(HttpMethod.Post, "/v1/pricing/estimate", body, cancellationToken);
    }
}
