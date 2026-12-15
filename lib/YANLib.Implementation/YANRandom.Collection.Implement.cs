namespace YANLib.Implementation;

internal static partial class YANRandom
{
    #region Private

    // The number of elements a GenerateRandoms call returns: size read as a non-negative int (null, negative, too large or not a
    // number: 0).
    private static int GetSize(object? size) => size.ParseImplement<uint>().ParseImplement<int>();

    // count elements of list drawn without replacement, by a partial Fisher-Yates shuffle of a copy: each step swaps a random
    // remaining position into place, so every position (not value: equal values at two positions can both be drawn) is used at
    // most once, in O(list.Count + count) time.
    private static T[] SampleWithoutReplacement<T>(T[] pool, int count)
    {
        var random = Random.Shared;
        var m = Math.Min(count, pool.Length);

        for (var i = 0; i < m; i++)
        {
            var j = random.Next(i, pool.Length);

            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        return m == pool.Length ? pool : pool[..m];
    }

    // n elements of pool (which the caller no longer needs, so it may be shuffled): drawn with replacement, or without it as
    // SampleWithoutReplacement does.
    private static T[] DrawFrom<T>(T[] pool, int n, bool allowDuplicates)
    {
        if (pool.Length is 0)
        {
            return [];
        }

        if (!allowDuplicates)
        {
            return SampleWithoutReplacement(pool, n);
        }

        var random = Random.Shared;
        var result = new T[n];

        for (var i = 0; i < result.Length; i++)
        {
            result[i] = pool[random.Next(pool.Length)];
        }

        return result;
    }

    #endregion

    // A materialized array: each element is drawn once (sequentially, from Random.Shared), so enumerating the result again gives
    // the same values; 8.x returned a lazy sequence (PLINQ for 1,000 or more elements) that drew new values on every enumeration.
    internal static T[] GenerateRandomsImplement<T>(object? min = null, object? max = null, object? size = null) where T : unmanaged
    {
        var result = new T[GetSize(size)];

        for (var i = 0; i < result.Length; i++)
        {
            result[i] = GenerateRandomImplement<T>(min, max);
        }

        return result;
    }

    // The input is read once (copied into an array); the result is a materialized array.
    internal static T[] GenerateRandomsImplement<T>(this IEnumerable<T>? input, object? size = null, bool allowDuplicates = true) where T : unmanaged
    {
        var n = GetSize(size);

        return input is null || n is 0 ? [] : DrawFrom([.. input], n, allowDuplicates);
    }

    internal static T[] GenerateRandomsImplement<T>(this System.Collections.IEnumerable? input, object? size = null, bool allowDuplicates = true) where T : unmanaged
        => input is null ? [] : input.Cast<object?>().GenerateRandomsImplement<T>(size, allowDuplicates);
}
