using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Who this API key belongs to — account identity, audit trail and notifications.</summary>
public sealed class Account
{
    private readonly HttpTransport _transport;

    internal Account(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns the account behind this API key.</summary>
    public Task<AccountModel> MeAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<AccountModel>(HttpMethod.Get, "/v1/account", null, cancellationToken);
    }

    /// <summary>Returns the signed-in user's profile, as the portal knows them.</summary>
    public Task<AccountProfile> ProfileAsync(CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<AccountProfile>(HttpMethod.Get, "/v1/account/profile", null, cancellationToken);
    }

    /// <summary>
    /// Returns this account's audit trail, newest first — what changed, when and
    /// from where. Scoped to the calling account by the API key.
    /// </summary>
    /// <param name="resourceType">Narrow to e.g. <c>api_key</c>, <c>vault</c>, <c>file</c> or <c>user_key</c>.</param>
    /// <param name="action">Narrow to one action, e.g. <c>apikey.revoked</c>.</param>
    /// <param name="limit">Maximum entries (capped server-side at 1000).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    public async Task<List<Dictionary<string, object?>>> AuditAsync(
        string? resourceType = null, string? action = null, int limit = 100,
        CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?> { ["limit"] = limit.ToString() };
        if (!string.IsNullOrEmpty(resourceType)) query["resource_type"] = resourceType;
        if (!string.IsNullOrEmpty(action)) query["action"] = action;

        var result = await _transport
            .GetWithQueryAsync<AuditListResponse>("/v1/audit", query, cancellationToken)
            .ConfigureAwait(false);
        return result.Entries ?? new List<Dictionary<string, object?>>();
    }

    /// <summary>
    /// Returns this account's notifications, newest first, with an unread badge
    /// count. Each item carries <c>id</c>, <c>type</c>, <c>title</c>, <c>body</c>,
    /// <c>is_read</c>, <c>action_url</c> and <c>created_at</c>.
    /// </summary>
    /// <param name="unreadOnly">Return only the unread ones (default all).</param>
    /// <param name="limit">Maximum items (capped server-side at 200).</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    public Task<NotificationList> NotificationsAsync(
        bool unreadOnly = false, int limit = 50, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?> { ["limit"] = limit.ToString() };
        if (unreadOnly) query["unread_only"] = "true";
        return _transport.GetWithQueryAsync<NotificationList>("/v1/notifications", query, cancellationToken);
    }

    /// <summary>Marks one notification read, or all of them. Returns how many changed.</summary>
    public async Task<int> MarkNotificationsReadAsync(
        string? notificationId = null, CancellationToken cancellationToken = default)
    {
        var body = string.IsNullOrEmpty(notificationId)
            ? new Dictionary<string, object?>()
            : new Dictionary<string, object?> { ["notification_id"] = notificationId };

        var result = await _transport
            .SendAsync<MarkNotificationsReadResponse>(HttpMethod.Post, "/v1/notifications/read", body, cancellationToken)
            .ConfigureAwait(false);
        return result.Marked;
    }

    /// <summary>
    /// A human-readable label for the signed-in account: the display name when
    /// set, otherwise a short form of the account id.
    /// </summary>
    public async Task<string> DisplayLabelAsync(CancellationToken cancellationToken = default)
    {
        var account = await MeAsync(cancellationToken).ConfigureAwait(false);
        var name = account.DisplayName?.Trim();
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        var identifier = account.Id ?? string.Empty;
        if (string.IsNullOrEmpty(identifier))
        {
            return "Account";
        }
        return $"Account {identifier[..Math.Min(8, identifier.Length)]}";
    }
}
