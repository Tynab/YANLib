
namespace YANLib.Implementation;

internal static partial class YANDateTime
{
    internal static IEnumerable<T?>? GetWeekOfYearsImplement<T>(this IEnumerable<object?>? input)
        => input.TryStartSinglePassImplement(out var source) ? source.Select(static x => x.GetWeekOfYearImplement<T>()) : default;
}
