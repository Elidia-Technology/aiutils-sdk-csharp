using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the referrals API.</summary>
public sealed class Referrals
{
    private readonly HttpTransport _transport;

    internal Referrals(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns the developer's current referral status.</summary>
    public Task<ReferralStatus> StatusAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<ReferralStatus>(HttpMethod.Get, "/v1/referrals", null, cancellationToken);
    }

    /// <summary>Enrolls the developer in the referral program.</summary>
    public Task<ReferralEnrollResult> EnrollAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<ReferralEnrollResult>(HttpMethod.Post, "/v1/referrals/enroll", null, cancellationToken);
    }

    /// <summary>Redeems a referral code for the developer.</summary>
    public Task<ReferralClaimResult> ClaimAsync(string referralCode, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?> { ["referral_code"] = referralCode };
        return _transport.SendAsync<ReferralClaimResult>(HttpMethod.Post, "/v1/referrals/claim", body, cancellationToken);
    }
}
