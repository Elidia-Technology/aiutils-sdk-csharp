using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to DT top-up packs and checkout/invoicing.</summary>
public sealed class Billing
{
    private readonly HttpTransport _transport;

    internal Billing(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns the available DT top-up packs.</summary>
    public async Task<List<BillingPack>> ListPacksAsync(CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<PackListResponse>(HttpMethod.Get, "/v1/billing/packs", null, cancellationToken)
            .ConfigureAwait(false);
        return result.Packs;
    }

    /// <summary>Starts a checkout session for the given pack.</summary>
    public Task<CheckoutResponse> CheckoutAsync(string packSlug, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?> { ["pack_slug"] = packSlug };
        return _transport.SendAsync<CheckoutResponse>(HttpMethod.Post, "/v1/billing/checkout", body, cancellationToken);
    }

    /// <summary>Downloads the PDF invoice for a transaction.</summary>
    public Task<byte[]> GetInvoiceAsync(string transactionId, CancellationToken cancellationToken = default)
    {
        return _transport.SendRawAsync(HttpMethod.Get, $"/v1/billing/invoice/{transactionId}", cancellationToken);
    }

    /// <summary>
    /// Re-verifies the caller's recent (last 7 days) pending checkout orders,
    /// recovering a payment whose modal callback never ran or whose Cashfree
    /// webhook was lost. Idempotent. No request body is required.
    /// </summary>
    public Task<ReconcileResponse> ReconcileAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<ReconcileResponse>(
            HttpMethod.Post, "/v1/billing/checkout/reconcile", null, cancellationToken);
    }
}
