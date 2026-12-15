using System.Diagnostics;
using YANLib.Implementation;
using static YANLib.Implementation.YANDateTime;

namespace YANLib;

/// <summary>
/// Provides extension methods for working with DateTime objects and related operations.
/// </summary>
/// <remarks>
/// This class contains methods for calculating week numbers, time differences between dates,
/// and performing time zone conversions on DateTime objects.
/// </remarks>
public static partial class YANDateTime
{
    /// <summary>
    /// Gets the week number of the year for the specified date.
    /// </summary>
    /// <typeparam name="T">The type of the input object that can be converted to a DateTime.</typeparam>
    /// <param name="input">The input object to get the week number from. If <c>null</c>, returns <c>0</c>.</param>
    /// <returns>The week number of the year for the specified date, or <c>0</c> if the input is <c>null</c> or cannot be converted to a DateTime.</returns>
    /// <remarks>
    /// The week number is the ISO 8601 week (<see cref="System.Globalization.ISOWeek.GetWeekOfYear(DateTime)"/>): weeks start on Monday and week 1 is the week that
    /// contains the first Thursday of the year, so the result is 1 to 53 and the same on every machine (for example <c>2027-01-01</c> is in week 53 of 2026).
    /// Up to 8.x the current culture's calendar, week rule and first day of the week were used.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static int GetWeekOfYear<T>(this T? input) => input.GetWeekOfYearImplement();

    /// <summary>
    /// Calculates the total number of months between two dates.
    /// </summary>
    /// <typeparam name="T">The type of the input objects that can be converted to DateTime.</typeparam>
    /// <param name="input1">The first date. If <c>null</c>, returns <c>0</c>.</param>
    /// <param name="input2">The second date. If <c>null</c>, returns <c>0</c>.</param>
    /// <returns>The absolute number of months between the two dates, or <c>0</c> if either input is <c>null</c> or cannot be converted to a DateTime.</returns>
    /// <remarks>
    /// The calculation is based on the difference in years and months, not on the exact number of days.
    /// The result is always a positive number, regardless of which date comes first.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static int TotalMonth<T>(T? input1, T? input2) => TotalMonthImplement(input1, input2);

    /// <summary>
    /// Changes the time zone of the specified DateTime.
    /// </summary>
    /// <param name="input">The DateTime to change the time zone of.</param>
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
    /// <returns>
    /// The clock time of <paramref name="input"/> in <paramref name="tzSrc"/> written in <paramref name="tzDst"/>, with <see cref="DateTimeKind.Utc"/> when the destination is
    /// UTC (an offset of <c>0</c> or a UTC time zone such as <c>"UTC"</c>) and <see cref="DateTimeKind.Unspecified"/> otherwise.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">The converted DateTime would be outside the range of <see cref="DateTime"/>.</exception>
    /// <remarks>
    /// <para>
    /// <paramref name="input"/> is read as a clock time in the source time zone, whatever its <see cref="DateTime.Kind"/>. With two hour offsets, the difference between
    /// them is added. When either argument is a time zone, the time is converted through UTC with the offset that zone has at that moment, so daylight saving time
    /// is applied: <c>new DateTime(2024, 7, 1, 12, 0, 0).ChangeTimeZone("UTC", "Europe/Paris")</c> is 14:00. A clock time that is ambiguous in a source time zone is
    /// read as standard time, and one that the zone skips is read with its base offset (as <see cref="TimeZoneInfo.GetUtcOffset(DateTime)"/> does).
    /// A string argument is read as a time zone ID when it contains a letter and <see cref="TimeZoneInfo.TryFindSystemTimeZoneById(string, out TimeZoneInfo?)"/> finds it;
    /// any other value is read as an offset in hours. To pass <see cref="TimeZoneInfo"/> objects with compile-time checking, use
    /// <see cref="ConvertTimeZone(DateTime, TimeZoneInfo, TimeZoneInfo)"/>.
    /// </para>
    /// <para>
    /// Up to 8.x the result kept the <see cref="DateTime.Kind"/> of <paramref name="input"/> (so <c>DateTime.UtcNow.ChangeTimeZone(0, 7)</c> stayed <see cref="DateTimeKind.Utc"/>),
    /// a time zone ID counted as <c>0</c>, and a result outside the range of <see cref="DateTime"/> returned <paramref name="input"/> unchanged.
    /// </para>
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static DateTime ChangeTimeZone(this DateTime input, object? tzSrc = null, object? tzDst = null) => input.ChangeTimeZoneImplement(tzSrc, tzDst);

    /// <summary>
    /// Converts the specified DateTime from one time zone to another.
    /// </summary>
    /// <param name="input">The DateTime to convert, read as a clock time in <paramref name="source"/> whatever its <see cref="DateTime.Kind"/>.</param>
    /// <param name="source">The time zone of <paramref name="input"/>.</param>
    /// <param name="destination">The time zone to convert to.</param>
    /// <returns>
    /// The clock time of <paramref name="input"/> in <paramref name="source"/> written in <paramref name="destination"/>, with <see cref="DateTimeKind.Utc"/> when
    /// <paramref name="destination"/> is UTC (it has the rules of <see cref="TimeZoneInfo.Utc"/>) and <see cref="DateTimeKind.Unspecified"/> otherwise.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="destination"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The converted DateTime would be outside the range of <see cref="DateTime"/>.</exception>
    /// <remarks>
    /// The time is converted through UTC with the offset each zone has at that moment, so daylight saving time is applied. A clock time that is ambiguous in
    /// <paramref name="source"/> is read as standard time, and one that <paramref name="source"/> skips is read with its base offset (as
    /// <see cref="TimeZoneInfo.GetUtcOffset(DateTime)"/> does), so this method does not throw for them as <see cref="TimeZoneInfo.ConvertTime(DateTime, TimeZoneInfo, TimeZoneInfo)"/>
    /// does for a skipped time. It converts as <see cref="ChangeTimeZone(DateTime, object, object)"/> does with two time zones.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static DateTime ConvertTimeZone(this DateTime input, TimeZoneInfo source, TimeZoneInfo destination) => input.ConvertTimeZoneImplement(source, destination);
}
