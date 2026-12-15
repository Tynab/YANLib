using System.Diagnostics;
using YANLib.Implementation;

namespace YANLib;

/// <summary>
/// Provides extension methods for working with collections of objects that can be converted to nullable DateTime.
/// </summary>
/// <remarks>
/// This partial class contains methods for processing collections of objects that can be converted to DateTime,
/// including changing time zones for lists and enumerable collections.
/// </remarks>
public static partial class YANDateTime
{
    /// <summary>
    /// Changes the time zone of all objects in the specified list after converting them to DateTime.
    /// </summary>
    /// <param name="input">The list of objects to convert to DateTime and change the time zone of. If <c>null</c> or empty, no action is taken.</param>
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
    /// This method modifies the list in-place, converting each object as <see cref="ChangeTimeZone(object, object, object)"/> does. If a converted value would be
    /// outside the range of <see cref="DateTime"/>, <see cref="ArgumentOutOfRangeException"/> is thrown and the list is left unchanged.
    /// Objects that cannot be converted to DateTime will be set to <c>null</c>.
    /// For large lists (1000+ elements), this method will use parallel processing for better performance.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static void ChangeTimeZone(this List<object?>? input, object? tzSrc = null, object? tzDst = null) => input.ChangeTimeZoneImplement(tzSrc, tzDst);

    /// <summary>
    /// Changes the time zone of all objects in the specified collection after converting them to DateTime.
    /// </summary>
    /// <param name="input">The collection of objects to convert to DateTime and change the time zone of. If <c>null</c> or empty, returns <c>null</c>.</param>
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
    /// <returns>A new collection containing the DateTime objects adjusted to the destination time zone, or <c>null</c> if the input is <c>null</c> or empty.</returns>
    /// <remarks>
    /// Unlike <see cref="ChangeTimeZone(List{object}, object, object)"/>, this method does not modify the original collection but returns a new one.
    /// Objects that cannot be converted to DateTime will result in <c>null</c> elements in the returned collection. The others are converted as
    /// <see cref="ChangeTimeZone(DateTime, object, object)"/> does; a value whose result would be outside the range of <see cref="DateTime"/> throws
    /// <see cref="ArgumentOutOfRangeException"/> when it is enumerated.
    /// The result is lazily evaluated and preserves input order. The input is enumerated once: at most its first element is read before the method returns, to tell
    /// whether it is empty, and enumerating the result goes on from there (a later enumeration of the result enumerates the input again).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<DateTime?>? ChangeTimeZones(this IEnumerable<object?>? input, object? tzSrc = null, object? tzDst = null) => input.ChangeTimeZonesImplement(tzSrc, tzDst);

    /// <summary>
    /// Changes the time zone of all objects in the specified non-generic collection after converting them to DateTime.
    /// </summary>
    /// <param name="input">The non-generic collection of objects to convert to DateTime and change the time zone of. If <c>null</c>, returns <c>null</c>.</param>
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
    /// <returns>A new collection containing the DateTime objects adjusted to the destination time zone, or <c>null</c> if the input is <c>null</c>.</returns>
    /// <remarks>
    /// This method first casts the non-generic collection to a generic collection of objects before processing.
    /// Objects that cannot be converted to DateTime will result in <c>null</c> elements in the returned collection. The others are converted as
    /// <see cref="ChangeTimeZone(DateTime, object, object)"/> does; a value whose result would be outside the range of <see cref="DateTime"/> throws
    /// <see cref="ArgumentOutOfRangeException"/> when it is enumerated.
    /// The result is lazily evaluated and preserves input order. The input is enumerated once: at most its first element is read before the method returns, to tell
    /// whether it is empty, and enumerating the result goes on from there (a later enumeration of the result enumerates the input again).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<DateTime?>? ChangeTimeZones(this System.Collections.IEnumerable? input, object? tzSrc = null, object? tzDst = null) => input.ChangeTimeZonesImplement(tzSrc, tzDst);
}
