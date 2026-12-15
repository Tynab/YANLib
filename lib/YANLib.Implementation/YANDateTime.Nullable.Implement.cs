
namespace YANLib.Implementation;

internal static partial class YANDateTime
{
    internal static DateTime? ChangeTimeZoneImplement(this object? input, object? tzSrc = null, object? tzDst = null)
        => ConvertCore(input, TimeZoneArgument.From(tzSrc), TimeZoneArgument.From(tzDst));
}
