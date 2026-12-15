using System.Diagnostics;
using YANLib.Implementation;

namespace YANLib;

/// <summary>
/// Provides extension methods for working with collections of DateTime objects.
/// </summary>
/// <remarks>
/// This partial class contains methods for processing collections of dates, including
/// calculating week numbers and performing time zone conversions on multiple DateTime objects.
/// </remarks>
public static partial class YANDateTime
{
    /// <summary>
    /// Gets the week numbers of the year for a collection of objects that can be converted to DateTime.
    /// </summary>
    /// <typeparam name="T">The type of the input objects that can be converted to DateTime.</typeparam>
    /// <param name="input">The collection of objects to get the week numbers from. If <c>null</c> or empty, returns <c>null</c>.</param>
    /// <returns>A collection of week numbers corresponding to each input object, or <c>null</c> if the input is <c>null</c> or empty.</returns>
    /// <remarks>
    /// The result is lazily evaluated and preserves input order. The input is enumerated once: at most its first element is read before the method returns, to tell
    /// whether it is empty, and enumerating the result goes on from there (a later enumeration of the result enumerates the input again).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<int>? GetWeekOfYears<T>(this IEnumerable<T?>? input) => input.GetWeekOfYearsImplement();

    /// <summary>
    /// Gets the week numbers of the year for an array of objects that can be converted to DateTime.
    /// </summary>
    /// <typeparam name="T">The type of the input objects that can be converted to DateTime.</typeparam>
    /// <param name="input">The array of objects to get the week numbers from. If <c>null</c> or empty, returns <c>null</c>.</param>
    /// <returns>A collection of week numbers corresponding to each input object, or <c>null</c> if the input is <c>null</c> or empty.</returns>
    /// <remarks>
    /// This method provides a convenient way to process an array of objects without having to explicitly cast it to <see cref="IEnumerable{T}"/>.
    /// The result is lazily evaluated and preserves input order. The input is enumerated once: at most its first element is read before the method returns, to tell
    /// whether it is empty, and enumerating the result goes on from there (a later enumeration of the result enumerates the input again).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<int>? GetWeekOfYears<T>(params T?[]? input) => input.GetWeekOfYearsImplement();

    /// <summary>
    /// Gets the week numbers of the year for a non-generic collection of objects that can be converted to DateTime.
    /// </summary>
    /// <typeparam name="T">The type to convert the week numbers to.</typeparam>
    /// <param name="input">The non-generic collection of objects to get the week numbers from. If <c>null</c>, returns <c>null</c>.</param>
    /// <returns>A collection of week numbers of type <typeparamref name="T"/> corresponding to each input object, or <c>null</c> if the input is <c>null</c>.</returns>
    /// <remarks>
    /// This method first casts the non-generic collection to a generic collection of objects before processing.
    /// The result is lazily evaluated and preserves input order. The input is enumerated once: at most its first element is read before the method returns, to tell
    /// whether it is empty, and enumerating the result goes on from there (a later enumeration of the result enumerates the input again).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<T?>? GetWeekOfYears<T>(this System.Collections.IEnumerable? input) => input.GetWeekOfYearsImplement<T>();

    /// <summary>
    /// Changes the time zone of all DateTime objects in the specified list.
    /// </summary>
    /// <param name="input">The list of DateTime objects to change the time zone of. If <c>null</c> or empty, no action is taken.</param>
    /// <param name="tzSrc">
    /// The source time zone: an offset in hours (a number or numeric text; <c>null</c> means <c>0</c>), a time zone ID that
    /// <see cref="TimeZoneInfo.TryFindSystemTimeZoneById(string, out TimeZoneInfo?)"/> finds (for example <c>"Asia/Ho_Chi_Minh"</c> or <c>"UTC"</c>), or a
    /// <see cref="TimeZoneInfo"/>.
    /// </param>
    /// <param name="tzDst">
    /// The destination time zone: an offset in hours (a number or numeric text; <c>null</c> means <c>0</c>), a time zone ID that
    /// <see cref="TimeZoneInfo.TryFindSystemTimeZoneById(string, out TimeZoneInfo?)"/> finds (for example <c>"Asia/Ho_Chi_Minh"</c> or <c>"UTC"</c>), or a
    /// <see cref="TimeZoneInfo"/>.
    /// </param>
    /// <remarks>
    /// This method modifies the list in-place, converting each DateTime as <see cref="ChangeTimeZone(DateTime, object, object)"/> does. If a converted value would be
    /// outside the range of <see cref="DateTime"/>, <see cref="ArgumentOutOfRangeException"/> is thrown and the list is left unchanged.
    /// For large lists (1000+ elements), this method will use parallel processing for better performance.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static void ChangeTimeZone(this List<DateTime>? input, object? tzSrc = null, object? tzDst = null) => input.ChangeTimeZoneImplement(tzSrc, tzDst);

    /// <summary>
    /// Changes the time zone of all DateTime objects in the specified list.
    /// </summary>
    /// <param name="input">The list of DateTime objects to change the time zone of. If <c>null</c> or empty, no action is taken.</param>
    /// <param name="tzSrc">
    /// The source time zone: an offset in hours (a number or numeric text; <c>null</c> means <c>0</c>), a time zone ID that
    /// <see cref="TimeZoneInfo.TryFindSystemTimeZoneById(string, out TimeZoneInfo?)"/> finds (for example <c>"Asia/Ho_Chi_Minh"</c> or <c>"UTC"</c>), or a
    /// <see cref="TimeZoneInfo"/>.
    /// </param>
    /// <param name="tzDst">
    /// The destination time zone: an offset in hours (a number or numeric text; <c>null</c> means <c>0</c>), a time zone ID that
    /// <see cref="TimeZoneInfo.TryFindSystemTimeZoneById(string, out TimeZoneInfo?)"/> finds (for example <c>"Asia/Ho_Chi_Minh"</c> or <c>"UTC"</c>), or a
    /// <see cref="TimeZoneInfo"/>.
    /// </param>
    /// <remarks>
    /// Unlike <see cref="ChangeTimeZone(List{DateTime}, object, object)"/>, this method does not modify the original collection but returns a new one.
    /// Each value is converted as <see cref="ChangeTimeZone(DateTime, object, object)"/> does; a value whose result would be outside the range of <see cref="DateTime"/>
    /// throws <see cref="ArgumentOutOfRangeException"/> when it is enumerated.
    /// The result is lazily evaluated and preserves input order. The input is enumerated once: at most its first element is read before the method returns, to tell
    /// whether it is empty, and enumerating the result goes on from there (a later enumeration of the result enumerates the input again).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<DateTime>? ChangeTimeZones(this IEnumerable<DateTime>? input, object? tzSrc = null, object? tzDst = null) => input.ChangeTimeZonesImplement(tzSrc, tzDst);
}
