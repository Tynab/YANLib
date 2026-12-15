using static System.Linq.Enumerable;

namespace YANLib.Implementation;

internal static partial class YANDateTime
{
    internal static void ChangeTimeZoneImplement(this List<object?>? input, object? tzSrc = null, object? tzDst = null)
    {
        if (input.IsNullEmptyImplement())
        {
            return;
        }

        var source = TimeZoneArgument.From(tzSrc);
        var destination = TimeZoneArgument.From(tzDst);

        ConvertInPlace(input, x => ConvertCore(x, source, destination));
    }

    internal static IEnumerable<DateTime?>? ChangeTimeZonesImplement(this IEnumerable<object?>? input, object? tzSrc = null, object? tzDst = null)
    {
        if (!input.TryStartSinglePassImplement(out var elements))
        {
            return default;
        }

        var source = TimeZoneArgument.From(tzSrc);
        var destination = TimeZoneArgument.From(tzDst);

        return elements.Select(x => ConvertCore(x, source, destination));
    }

    internal static IEnumerable<DateTime?>? ChangeTimeZonesImplement(this System.Collections.IEnumerable? input, object? tzSrc = null, object? tzDst = null)
        => input is null ? default : input.Cast<object?>().ChangeTimeZonesImplement(tzSrc, tzDst);
}
