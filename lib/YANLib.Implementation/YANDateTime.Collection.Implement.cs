using static System.Linq.Enumerable;

namespace YANLib.Implementation;

internal static partial class YANDateTime
{
    internal static IEnumerable<int>? GetWeekOfYearsImplement<T>(this IEnumerable<T?>? input)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(static x => x.GetWeekOfYearImplement()) : default;

    internal static IEnumerable<T?>? GetWeekOfYearsImplement<T>(this System.Collections.IEnumerable? input) => input is null ? default : input.Cast<object?>().GetWeekOfYearsImplement<T>();

    internal static void ChangeTimeZoneImplement(this List<DateTime>? input, object? tzSrc = null, object? tzDst = null)
    {
        if (input.IsNullEmptyImplement())
        {
            return;
        }

        var source = TimeZoneArgument.From(tzSrc);
        var destination = TimeZoneArgument.From(tzDst);

        ConvertInPlace(input, x => ConvertCore(x, source, destination));
    }

    internal static IEnumerable<DateTime>? ChangeTimeZonesImplement(this IEnumerable<DateTime>? input, object? tzSrc = null, object? tzDst = null)
    {
        if (!input.TryStartSinglePassImplement(out var elements))
        {
            return input;
        }

        var source = TimeZoneArgument.From(tzSrc);
        var destination = TimeZoneArgument.From(tzDst);

        return elements.Select(x => ConvertCore(x, source, destination));
    }
}
