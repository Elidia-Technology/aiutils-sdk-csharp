using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

/// <summary>The account behind this API key.</summary>
public sealed class AccountModel
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("portal_user_id")]
    public long? PortalUserId { get; set; }

    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("avatar_url")]
    public string? AvatarUrl { get; set; }

    [JsonPropertyName("account_type")]
    public string? AccountType { get; set; }

    [JsonPropertyName("is_sandbox")]
    public bool IsSandbox { get; set; }

    [JsonPropertyName("is_verified_developer")]
    public bool IsVerifiedDeveloper { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }

    [JsonPropertyName("note")]
    public string? Note { get; set; }
}

/// <summary>
/// The signed-in user's profile, mirrored from the portal. Every field is
/// nullable because the portal genuinely has gaps — most users have a name,
/// very few have a phone or an avatar.
/// </summary>
public sealed class AccountProfile
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("portal_user_id")]
    public long? PortalUserId { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("full_name")]
    public string? FullName { get; set; }

    [JsonPropertyName("avatar_url")]
    public string? AvatarUrl { get; set; }

    [JsonPropertyName("bio")]
    public string? Bio { get; set; }

    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("state")]
    public string? State { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }

    [JsonPropertyName("account_type")]
    public string? AccountType { get; set; }

    [JsonPropertyName("is_sandbox")]
    public bool IsSandbox { get; set; }

    [JsonPropertyName("is_verified_developer")]
    public bool IsVerifiedDeveloper { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("profile_synced_at")]
    public string? ProfileSyncedAt { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

/// <summary>One in-app notification.</summary>
public sealed class NotificationItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("body")]
    public string? Body { get; set; }

    [JsonPropertyName("is_read")]
    public bool IsRead { get; set; }

    [JsonPropertyName("action_url")]
    public string? ActionUrl { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

/// <summary>A page of notifications, newest first, with an unread badge count.</summary>
public sealed class NotificationList
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("unread")]
    public int Unread { get; set; }

    [JsonPropertyName("items")]
    public List<NotificationItem> Items { get; set; } = new();
}

internal sealed class AuditListResponse
{
    [JsonPropertyName("entries")]
    public List<Dictionary<string, object?>>? Entries { get; set; }
}

internal sealed class MarkNotificationsReadResponse
{
    [JsonPropertyName("marked")]
    public int Marked { get; set; }
}
