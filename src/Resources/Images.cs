using AiUtils.Sdk.Internal;
using AiUtils.Sdk.Models;

namespace AiUtils.Sdk.Resources;

/// <summary>Access to the image generation API.</summary>
public sealed class Images
{
    private readonly HttpTransport _transport;

    internal Images(HttpTransport transport)
    {
        _transport = transport;
    }

    /// <summary>Creates one or more images from a text prompt.</summary>
    public Task<ImageResponse> GenerateAsync(ImageRequest request, CancellationToken cancellationToken = default)
    {
        return _transport.SendAsync<ImageResponse>(HttpMethod.Post, "/v1/images/generations", request, cancellationToken);
    }
}
