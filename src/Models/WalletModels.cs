using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class WalletBalance
{
    [JsonPropertyName("balance_dt")]
    public double BalanceDt { get; set; }

    [JsonPropertyName("subscription_dt")]
    public double SubscriptionDt { get; set; }

    [JsonPropertyName("payg_dt")]
    public double PaygDt { get; set; }

    [JsonPropertyName("daily_dt_limit")]
    public double? DailyDtLimit { get; set; }

    [JsonPropertyName("daily_dt_used")]
    public double DailyDtUsed { get; set; }

    [JsonPropertyName("lifetime_earned_dt")]
    public double LifetimeEarned { get; set; }

    [JsonPropertyName("lifetime_spent_dt")]
    public double LifetimeSpent { get; set; }
}

public sealed class Transaction
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("amount_dt")]
    public double AmountDt { get; set; }

    [JsonPropertyName("balance_after_dt")]
    public double BalanceAfter { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("reference_id")]
    public string? ReferenceId { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

public sealed class TransactionList
{
    [JsonPropertyName("transactions")]
    public List<Transaction> Transactions { get; set; } = new();

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }
}

/// <summary>Filters and pagination for wallet transaction history.</summary>
public sealed class TransactionParams
{
    public int? Limit { get; set; }
    public string? After { get; set; }

    /// <summary>
    /// When <c>true</c>, <see cref="Resources.Wallet.TransactionsAsync"/> walks every page using
    /// the last transaction's <see cref="Transaction.CreatedAt"/> as the cursor and returns the
    /// full accumulated list with <see cref="TransactionList.HasMore"/> set to <c>false</c>.
    /// </summary>
    public bool AutoPaginate { get; set; }
}
