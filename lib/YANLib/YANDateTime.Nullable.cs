using System.Diagnostics;
using YANLib.Implementation;

namespace YANLib;

/// <summary>
/// Provides extension methods for working with nullable DateTime objects.
/// </summary>
/// <remarks>
/// This partial class contains methods specifically designed to handle nullable DateTime objects
/// and objects that can be converted to nullable DateTime.
/// </remarks>
public static partial class YANDateTime
{
    /// <summary>
    /// Changes the time zone of the specified object after converting it to a nullable DateTime.
    /// </summary>
    /// <param name="input">The object to convert to DateTime and change the time zone of. If <c>null</c> or cannot be converted to DateTime, returns <c>null</c>.</param>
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
    /// <returns>The DateTime adjusted to the destination time zone, or <c>null</c> if the input is <c>null</c> or cannot be converted to a DateTime.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The converted DateTime would be outside the range of <see cref="DateTime"/>.</exception>
    /// <remarks>
    /// This method first attempts to convert the input object to a DateTime. If successful, it converts it as <see cref="ChangeTimeZone(DateTime, object, object)"/>
    /// does (time zone IDs with daylight saving time, <see cref="DateTimeKind.Utc"/> for a UTC destination and <see cref="DateTimeKind.Unspecified"/> otherwise).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static DateTime? ChangeTimeZone(this object? input, object? tzSrc = null, object? tzDst = null) => input.ChangeTimeZoneImplement(tzSrc, tzDst);
}
