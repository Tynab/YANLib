namespace YANLib.Implementation;

internal static partial class YANRandom
{
    // The input is read once: each element is parsed to T (as GenerateRandom<T>(IEnumerable<object?>) parses its pick), then the
    // elements are drawn as GenerateRandomsImplement(IEnumerable<T>) draws them.
    internal static T[] GenerateRandomsImplement<T>(this IEnumerable<object?>? input, object? size = null, bool allowDuplicates = true) where T : unmanaged
    {
        var n = GetSize(size);

        return input is null || n is 0 ? [] : DrawFrom([.. input.Select(static x => x.ParseImplement<T>())], n, allowDuplicates);
    }
}
