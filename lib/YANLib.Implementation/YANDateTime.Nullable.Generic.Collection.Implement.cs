using static System.Linq.Enumerable;

namespace YANLib.Implementation;

internal static partial class YANDateTime
{
    internal static IEnumerable<DateTime?>? ChangeTimeZonesImplement<T>(this IEnumerable<T?>? input, object? tzSrc = null, object? tzDst = null)
    {
        if (!input.TryStartSinglePassImplement(out var elements))
        {
            return default;
        }

        var source = TimeZoneArgument.From(tzSrc);
        var destination = TimeZoneArgument.From(tzDst);

        return elements.Select(x => ConvertCore(x, source, destination));
    }
}
