using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class TeamMember
{
    [JsonPropertyName("developer_id")]
    public string DeveloperId { get; set; } = string.Empty;

    [JsonPropertyName("role")]
    public string? Role { get; set; }

    [JsonPropertyName("joined_at")]
    public string? JoinedAt { get; set; }
}

public sealed class Team
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("owner_id")]
    public string? OwnerId { get; set; }

    [JsonPropertyName("members")]
    public List<TeamMember>? Members { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

public sealed class TeamKey
{
    [JsonPropertyName("key_id")]
    public string KeyId { get; set; } = string.Empty;

    [JsonPropertyName("prefix")]
    public string? Prefix { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("scopes")]
    public List<string>? Scopes { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

internal sealed class TeamListResponse
{
    [JsonPropertyName("teams")]
    public List<Team> Teams { get; set; } = new();
}

internal sealed class TeamKeyListResponse
{
    [JsonPropertyName("keys")]
    public List<TeamKey> Keys { get; set; } = new();
}
