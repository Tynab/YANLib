using System.Text.Json;

namespace YANLib.Implementation;

internal static partial class YANJson
{
    internal static IEnumerable<string?>? SerializesImplement<T>(this IEnumerable<T?>? input, JsonSerializerOptions? options = null)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(x => x.SerializeImplement(options)) : default;

    internal static IEnumerable<byte[]?>? SerializesToBytesImplement<T>(this IEnumerable<T?>? input, JsonSerializerOptions? options = null)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(x => x.SerializeToBytesImplement(options)) : default;
}
