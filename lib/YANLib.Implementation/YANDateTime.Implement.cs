using System.Globalization;
using System.Runtime.ExceptionServices;
using static System.DateTime;

namespace YANLib.Implementation;

internal static partial class YANDateTime
{
    #region Private

    private static readonly long MaxTicks = MaxValue.Ticks;

    // The largest offset in hours that can be added to a DateTime without leaving its range.
    private static readonly double MaxOffsetHours = MaxValue.Ticks / TimeSpan.TicksPerHour;

    // A time zone argument of ChangeTimeZone: a TimeZoneInfo, a time zone ID (a string with a letter that
    // TimeZoneInfo.TryFindSystemTimeZoneById finds, such as "Asia/Ho_Chi_Minh" or "UTC"), or else an offset in hours
    // (null, a number, or anything Parse reads as a double; what it cannot read counts as 0).
    private readonly struct TimeZoneArgument
    {
        private readonly TimeZoneInfo? _zone;
        private readonly double _hours;

        private TimeZoneArgument(TimeZoneInfo? zone, double hours)
        {
            _zone = zone;
            _hours = hours;
        }

        public bool IsZone => _zone is not null;

        public double Hours => _hours;

        // Whether a result in this time zone is UTC: an offset of 0 hours, or a zone with the rules of UTC (UTC, Etc/UTC, Etc/GMT, ...).
        public bool IsUtc => _zone is null ? _hours == 0 : _zone.HasSameRules(TimeZoneInfo.Utc);

        public static TimeZoneArgument From(object? value) => value switch
        {
            TimeZoneInfo zone => new(zone, 0),
            string text when text.AsSpan().ContainsAnyExcept("0123456789+-.,eE \t") && TimeZoneInfo.TryFindSystemTimeZoneById(text.Trim(), out var zone) => new(zone, 0),
            _ => new(null, value.ParseImplement<double>())
        };

        public static TimeZoneArgument From(TimeZoneInfo zone) => new(zone, 0);

        // The offset from UTC in ticks: for a zone, at the given clock time in that zone (Kind Unspecified: an ambiguous time
        // counts as standard time and a time in a skipped interval gets the base offset, as TimeZoneInfo.GetUtcOffset does) or at
        // the given UTC instant (Kind Utc).
        public long GetOffsetTicks(DateTime dateTime) => _zone is null ? HoursToTicks(_hours) : _zone.GetUtcOffset(dateTime).Ticks;
    }

    // Hours as ticks, as DateTime.AddHours adds them; an offset that cannot fit in the range of DateTime (or NaN) throws.
    private static long HoursToTicks(double hours)
    {
        if (!(Math.Abs(hours) <= MaxOffsetHours))
        {
            throw OutOfRange();
        }

        var integral = Math.Truncate(hours);

        return (long)integral * TimeSpan.TicksPerHour + (long)((hours - integral) * TimeSpan.TicksPerHour);
    }

    private static long AddTicksInRange(long ticks, long offset)
    {
        var result = ticks + offset;

        return result < 0 || result > MaxTicks ? throw OutOfRange() : result;
    }

    private static ArgumentOutOfRangeException OutOfRange()
        => new("input", "The date and time converted to the destination time zone is outside the range of DateTime.");

    // Reads the clock time of input in source and writes it in destination. The Kind of input is ignored; the result has Kind
    // Utc when destination is UTC and Unspecified otherwise.
    private static DateTime ConvertCore(DateTime input, TimeZoneArgument source, TimeZoneArgument destination)
    {
        long ticks;

        if (!source.IsZone && !destination.IsZone)
        {
            // Two offsets: the difference is added at once, as in 8.x.
            ticks = AddTicksInRange(input.Ticks, HoursToTicks(destination.Hours - source.Hours));
        }
        else
        {
            var utcTicks = AddTicksInRange(input.Ticks, -source.GetOffsetTicks(SpecifyKind(input, DateTimeKind.Unspecified)));

            ticks = AddTicksInRange(utcTicks, destination.GetOffsetTicks(new DateTime(utcTicks, DateTimeKind.Utc)));
        }

        return new DateTime(ticks, destination.IsUtc ? DateTimeKind.Utc : DateTimeKind.Unspecified);
    }

    // An object as ChangeTimeZone(object) reads it: a DateTime as is, anything else parsed; null when it is not a date.
    private static DateTime? ConvertCore(object? input, TimeZoneArgument source, TimeZoneArgument destination)
    {
        var dt = input is DateTime d ? d : input.ParseImplement<DateTime?>();

        return dt.HasValue ? ConvertCore(dt.Value, source, destination) : default(DateTime?);
    }

    // Converts every element into a new array first and then copies it back, so that an exception (an out-of-range result)
    // leaves the list unchanged; a list of 1,000 or more elements is converted in parallel, and the first exception is rethrown
    // as itself instead of in the AggregateException of Parallel.For.
    private static void ConvertInPlace<T>(List<T> input, Func<T, T> convert)
    {
        var results = new T[input.Count];

        if (input.Count < 1_000)
        {
            for (var i = 0; i < input.Count; i++)
            {
                results[i] = convert(input[i]);
            }
        }
        else
        {
            try
            {
                _ = Parallel.For(0, input.Count, i => results[i] = convert(input[i]));
            }
            catch (AggregateException exception) when (exception.InnerExceptions.Count > 0)
            {
                ExceptionDispatchInfo.Throw(exception.InnerExceptions[0]);
            }
        }

        for (var i = 0; i < results.Length; i++)
        {
            input[i] = results[i];
        }
    }

    #endregion

    // GetWeekOfYear takes no calendar rule, so the week number is the ISO 8601 week (weeks start on Monday, week 1 holds the
    // first Thursday), the same on every machine; 8.x used the calendar, week rule and first day of the week of the current culture.
    internal static int GetIsoWeekOfYearImplement(DateTime input) => ISOWeek.GetWeekOfYear(input);

    internal static int GetWeekOfYearImplement<T>(this T? input) => input.GetWeekOfYearImplement<int>().ParseImplement<int>();

    internal static int TotalMonthImplement<T>(T? input1, T? input2) => TotalMonthImplement<int>(input1, input2).ParseImplement<int>();

    internal static DateTime ChangeTimeZoneImplement(this DateTime input, object? tzSrc = null, object? tzDst = null)
        => ConvertCore(input, TimeZoneArgument.From(tzSrc), TimeZoneArgument.From(tzDst));

    internal static DateTime ConvertTimeZoneImplement(this DateTime input, TimeZoneInfo source, TimeZoneInfo destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        return ConvertCore(input, TimeZoneArgument.From(source), TimeZoneArgument.From(destination));
    }
}
