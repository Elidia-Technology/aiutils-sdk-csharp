using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>
/// The vault subscription — the paid tier of file storage. Upload and download
/// are free; a vault keeps files encrypted under the account's own key and
/// never deletes them. Cancelling never deletes anything either.
/// </summary>
public sealed class Vault
{
    // Mirrors the server's ck_developer_vaults_tier CHECK constraint so a typo
    // fails here instead of spending a round trip to be rejected.
    private static readonly string[] ValidTiers = { "vault_15", "vault_50", "vault_500" };

    private readonly HttpTransport _transport;

    internal Vault(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns the purchasable tiers, their capacities and prices.</summary>
    public async Task<List<Dictionary<string, object?>>> TiersAsync(CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<VaultTiersResponse>(HttpMethod.Get, "/v1/vault/tiers", null, cancellationToken)
            .ConfigureAwait(false);
        return result.Tiers ?? new List<Dictionary<string, object?>>();
    }

    /// <summary>
    /// Returns this account's vault, or <c>null</c> when there is no
    /// subscription. The record carries <c>bytes_used</c> and
    /// <c>bytes_available</c>, which is what to check before a large upload.
    /// </summary>
    public async Task<VaultModel?> GetAsync(CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<VaultEnvelope>(HttpMethod.Get, "/v1/vault", null, cancellationToken)
            .ConfigureAwait(false);
        return result.Vault;
    }

    /// <summary>
    /// Starts a vault subscription, or reactivates a read-only one. Charges the
    /// tier's monthly DT immediately and grants capacity for 30 days.
    /// </summary>
    /// <param name="tier">One of <c>vault_15</c>, <c>vault_50</c>, <c>vault_500</c>.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    public Task<VaultModel> SubscribeAsync(string tier, CancellationToken cancellationToken = default)
    {
        ValidateTier(tier);
        var body = new Dictionary<string, object?> { ["tier"] = tier };
        return _transport.SendAsync<VaultModel>(HttpMethod.Post, "/v1/vault", body, cancellationToken);
    }

    /// <summary>
    /// Moves to a different tier. Upgrades are prorated; downgrades never delete
    /// files.
    /// </summary>
    /// <param name="tier">One of <c>vault_15</c>, <c>vault_50</c>, <c>vault_500</c>.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    public Task<VaultModel> ChangeTierAsync(string tier, CancellationToken cancellationToken = default)
    {
        ValidateTier(tier);
        var body = new Dictionary<string, object?> { ["tier"] = tier };
        return _transport.SendAsync<VaultModel>(HttpMethod.Patch, "/v1/vault", body, cancellationToken);
    }

    /// <summary>
    /// Stops the subscription renewing. Deletes nothing: the vault stays active
    /// until the period already paid for ends, then becomes read-only.
    /// </summary>
    public Task CancelAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync(HttpMethod.Delete, "/v1/vault", null, cancellationToken);
    }

    /// <summary>Undoes a cancellation that has not taken effect yet.</summary>
    public Task<VaultModel> ResumeAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<VaultModel>(HttpMethod.Post, "/v1/vault/resume", null, cancellationToken);
    }

    /// <summary>Returns the billing audit trail — every DT movement against this vault.</summary>
    public async Task<List<Dictionary<string, object?>>> ChargesAsync(
        int limit = 50, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?> { ["limit"] = limit.ToString() };
        var result = await _transport
            .GetWithQueryAsync<VaultChargesResponse>("/v1/vault/charges", query, cancellationToken)
            .ConfigureAwait(false);
        return result.Charges ?? new List<Dictionary<string, object?>>();
    }

    private static void ValidateTier(string tier)
    {
        if (string.IsNullOrEmpty(tier) || Array.IndexOf(ValidTiers, tier) < 0)
        {
            throw new ArgumentException(
                $"tier must be one of {string.Join(", ", ValidTiers)}, got {tier ?? "null"}",
                nameof(tier));
        }
    }
}
