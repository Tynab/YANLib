using System.Text.Json;
using static System.Text.Json.JsonNamingPolicy;
using static System.Text.Json.JsonSerializer;

namespace YANLib.Implementation;

internal static partial class YANJson
{
    private static readonly JsonSerializerOptions IsPropertyNameCaseInsensitive = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly JsonSerializerOptions CamelCasePropertyNamingPolicy = new()
    {
        PropertyNamingPolicy = CamelCase
    };

    internal static string? SerializeImplement(this object? input, JsonSerializerOptions? options = null)
        => input is null ? default : options is null ? Serialize(input, CamelCasePropertyNamingPolicy) : Serialize(input, options);

    internal static byte[]? SerializeToBytesImplement(this object? input, JsonSerializerOptions? options = null)
        => input is null ? default : options is null ? SerializeToUtf8Bytes(input, CamelCasePropertyNamingPolicy) : SerializeToUtf8Bytes(input, options);

    // Only malformed JSON (JsonException, which includes JSON that does not fit T) gives default; any other exception, such
    // as NotSupportedException for a type that System.Text.Json cannot handle, propagates.
    internal static T? DeserializeImplement<T>(this string? input, JsonSerializerOptions? options = null) => input.TryDeserializeImplement<T>(out var result, options) ? result : default;

    internal static T? DeserializeFromBytesImplement<T>(this byte[]? input, JsonSerializerOptions? options = null) => input.TryDeserializeFromBytesImplement<T>(out var result, options) ? result : default;

    internal static bool TryDeserializeImplement<T>(this string? input, out T? result, JsonSerializerOptions? options = null)
    {
        result = default;

        if (input.IsNullWhiteSpaceImplement())
        {
            return false;
        }

        try
        {
            result = Deserialize<T>(input, options ?? IsPropertyNameCaseInsensitive);

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    // An empty or white-space byte array is not valid JSON, so it gives false like any other malformed input.
    internal static bool TryDeserializeFromBytesImplement<T>(this byte[]? input, out T? result, JsonSerializerOptions? options = null)
    {
        result = default;

        if (input is null)
        {
            return false;
        }

        try
        {
            result = Deserialize<T>(input, options ?? IsPropertyNameCaseInsensitive);

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
