using System.Text.Json;

namespace YANLib.Implementation;

internal static partial class YANJson
{
    internal static IEnumerable<string?>? SerializesImplement(this IEnumerable<object?>? input, JsonSerializerOptions? options = null)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(x => x.SerializeImplement(options)) : default;

    internal static IEnumerable<string?>? SerializesImplement(this System.Collections.IEnumerable? input, JsonSerializerOptions? options = null)
        => input is null ? default : input.Cast<object?>().SerializesImplement(options);

    internal static IEnumerable<byte[]?>? SerializesToBytesImplement(this IEnumerable<object?>? input, JsonSerializerOptions? options = null)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(x => x.SerializeToBytesImplement(options)) : default;

    internal static IEnumerable<byte[]?>? SerializesToBytesImplement(this System.Collections.IEnumerable? input, JsonSerializerOptions? options = null)
        => input is null ? default : input.Cast<object?>().SerializesToBytesImplement(options);

    internal static IEnumerable<T?>? DeserializesImplement<T>(this IEnumerable<string?>? input, JsonSerializerOptions? options = null)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(x => x.DeserializeImplement<T>(options)) : default;

    internal static IEnumerable<T?>? DeserializesFromBytesImplement<T>(this IEnumerable<byte[]?>? input, JsonSerializerOptions? options = null)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(x => x.DeserializeFromBytesImplement<T>(options)) : default;
}
