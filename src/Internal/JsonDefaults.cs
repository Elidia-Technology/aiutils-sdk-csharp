using System.Text.Json;
using System.Text.Json.Serialization;

namespace AiUtils.Sdk.Internal;

/// <summary>Shared <see cref="JsonSerializerOptions"/> used across the SDK.</summary>
internal static class JsonDefaults
{
    public static readonly JsonSerializerOptions Options = Create();

    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
        };
        options.Converters.Add(new ObjectJsonConverter());
        return options;
    }
}
