using System.Net.Http.Headers;
using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the files API.</summary>
public sealed class Files
{
    private readonly HttpTransport _transport;

    internal Files(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Returns all files previously uploaded by the developer.</summary>
    public async Task<List<FileObject>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = await _transport
            .SendAsync<FileListResponse>(HttpMethod.Get, "/v1/files", null, cancellationToken)
            .ConfigureAwait(false);

        if (result.Files is { Count: > 0 })
        {
            return result.Files;
        }
        return result.Data ?? new List<FileObject>();
    }

    /// <summary>Uploads a local file for use with other API endpoints.</summary>
    public async Task<FileObject> UploadAsync(string filePath, string purpose, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"aiutils: open file: {filePath}", filePath);
        }

        var fileBytes = await File.ReadAllBytesAsync(filePath, cancellationToken).ConfigureAwait(false);

        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        content.Add(fileContent, "file", Path.GetFileName(filePath));
        content.Add(new StringContent(purpose), "purpose");

        return await _transport.SendMultipartAsync<FileObject>("/v1/files", content, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Returns research decks this account has published, newest first. Each
    /// entry carries the question its run answered, when it expires, and an
    /// <c>open_url</c> for fetching the HTML back.
    /// </summary>
    public async Task<List<Dictionary<string, object?>>> ArtifactsAsync(
        int limit = 50, CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?> { ["limit"] = limit.ToString() };
        var result = await _transport
            .GetWithQueryAsync<ArtifactsResponse>("/v1/artifacts", query, cancellationToken)
            .ConfigureAwait(false);
        return result.Artifacts ?? new List<Dictionary<string, object?>>();
    }

    /// <summary>Full record for one file (GET /v1/files/{id}). Owner-scoped.</summary>
    public Task<FileMetadata> GetMetadataAsync(string fileId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<FileMetadata>(
            HttpMethod.Get, $"/v1/files/{fileId}", null, cancellationToken);
    }

    /// <summary>
    /// A file's ORIGINAL bytes. Decryption and decompression happen server-side
    /// and the checksum is verified before the bytes are returned, so the
    /// result is byte-identical to what was uploaded.
    /// </summary>
    public Task<byte[]> DownloadAsync(string fileId, CancellationToken cancellationToken = default)
    {
        return _transport.SendRawAsync(
            HttpMethod.Get, $"/v1/files/{fileId}/content", cancellationToken);
    }

    /// <summary>Deletes a file and releases any vault space it held.</summary>
    public Task DeleteAsync(string fileId, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync(
            HttpMethod.Delete, $"/v1/files/{fileId}", null, cancellationToken);
    }
}
