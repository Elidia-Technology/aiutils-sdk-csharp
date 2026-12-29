using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class ReferredDev
{
    [JsonPropertyName("developer_id")]
    public string DeveloperId { get; set; } = string.Empty;

    [JsonPropertyName("claimed_at")]
    public string? ClaimedAt { get; set; }
}

public sealed class ReferralStatus
{
    [JsonPropertyName("referral_code")]
    public string ReferralCode { get; set; } = string.Empty;

    [JsonPropertyName("referral_url")]
    public string? ReferralUrl { get; set; }

    [JsonPropertyName("reward_dt")]
    public int RewardDt { get; set; }

    [JsonPropertyName("total_referrals")]
    public int TotalReferrals { get; set; }

    [JsonPropertyName("total_earned_dt")]
    public int TotalEarnedDt { get; set; }

    [JsonPropertyName("referred_developers")]
    public List<ReferredDev>? ReferredDevelopers { get; set; }
}

public sealed class ReferralEnrollResult
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("referral_code")]
    public string? ReferralCode { get; set; }

    [JsonPropertyName("referral_url")]
    public string? ReferralUrl { get; set; }
}

public sealed class ReferralClaimResult
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("reward_dt")]
    public int RewardDt { get; set; }

    [JsonPropertyName("referral_code")]
    public string? ReferralCode { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
