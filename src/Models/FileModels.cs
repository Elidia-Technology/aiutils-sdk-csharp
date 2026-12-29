using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Models;

public sealed class FileObject
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("filename")]
    public string? Filename { get; set; }

    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }

    [JsonPropertyName("bytes")]
    public long Bytes { get; set; }

    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; set; }
}

internal sealed class FileListResponse
{
    [JsonPropertyName("files")]
    public List<FileObject>? Files { get; set; }

    [JsonPropertyName("data")]
    public List<FileObject>? Data { get; set; }
}

internal sealed class ArtifactsResponse
{
    [JsonPropertyName("artifacts")]
    public List<Dictionary<string, object?>>? Artifacts { get; set; }
}

/// <summary>Full record for one file (GET /v1/files/{id}).</summary>
public sealed class FileMetadata
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("filename")]
    public string? Filename { get; set; }

    [JsonPropertyName("content_type")]
    public string? ContentType { get; set; }

    [JsonPropertyName("bytes_stored")]
    public long BytesStored { get; set; }

    [JsonPropertyName("bytes_original")]
    public long BytesOriginal { get; set; }

    [JsonPropertyName("compression")]
    public string? Compression { get; set; }

    [JsonPropertyName("checksum_sha256")]
    public string? ChecksumSha256 { get; set; }

    [JsonPropertyName("encrypted")]
    public bool Encrypted { get; set; }

    /// <summary>Unix seconds.</summary>
    [JsonPropertyName("created_at")]
    public long? CreatedAt { get; set; }

    /// <summary>Unix seconds; null when the file is kept indefinitely (vaulted).</summary>
    [JsonPropertyName("expires_at")]
    public long? ExpiresAt { get; set; }

    [JsonPropertyName("vaulted")]
    public bool Vaulted { get; set; }

    [JsonPropertyName("project_id")]
    public string? ProjectId { get; set; }

    [JsonPropertyName("uploaded_by_key_id")]
    public string? UploadedByKeyId { get; set; }

    [JsonPropertyName("purpose")]
    public string? Purpose { get; set; }
}
