using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the teams API.</summary>
public sealed class Teams
{
    private readonly HttpTransport _transport;

    internal Teams(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Creates a new team owned by the calling developer.</summary>
    public Task<Team> CreateAsync(string name, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?> { ["name"] = name };
        return _transport.SendAsync<Team>(HttpMethod.Post, "/v1/teams", body, cancellationToken);
    }

    /// <summary>Returns all teams the developer belongs to.</summary>
    public async Task<List<Team>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<TeamListResponse>(HttpMethod.Get, "/v1/teams", null, cancellationToken)
            .ConfigureAwait(false);
        return result.Teams;
    }

    /// <summary>Fetches a single team by ID.</summary>
    public Task<Team> GetAsync(string teamId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<Team>(HttpMethod.Get, $"/v1/teams/{teamId}", null, cancellationToken);
    }

    /// <summary>Adds a developer to a team with the given role (defaults to "member").</summary>
    public Task AddMemberAsync(string teamId, string developerId, string? role = null, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["developer_id"] = developerId,
            ["role"] = string.IsNullOrEmpty(role) ? "member" : role,
        };
        return _transport.SendAsync(HttpMethod.Post, $"/v1/teams/{teamId}/members", body, cancellationToken);
    }

    /// <summary>Removes a developer from a team.</summary>
    public Task RemoveMemberAsync(string teamId, string developerId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync(HttpMethod.Delete, $"/v1/teams/{teamId}/members/{developerId}", null, cancellationToken);
    }

    /// <summary>Assigns an existing API key to a team.</summary>
    public Task AssignKeyAsync(string keyId, string teamId, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object?> { ["key_id"] = keyId, ["team_id"] = teamId };
        return _transport.SendAsync(HttpMethod.Post, "/v1/teams/assign-key", body, cancellationToken);
    }

    /// <summary>Lists the API keys assigned to a team.</summary>
    public async Task<List<TeamKey>> ListKeysAsync(string teamId, CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<TeamKeyListResponse>(HttpMethod.Get, $"/v1/teams/{teamId}/keys", null, cancellationToken)
            .ConfigureAwait(false);
        return result.Keys;
    }
}
