using static System.Linq.Enumerable;

namespace YANLib.Implementation;

internal static partial class YANEnumerable
{
    // Every conversion enumerates its source once: a null source gives an empty result, and an empty one gives an empty result by enumerating
    // nothing more. (8.x checked emptiness with Any() first and then enumerated again, so a single-pass source such as
    // BlockingCollection<T>.GetConsumingEnumerable() lost its first item and a generator ran twice.)

    /// <summary>
    /// Parses each element of <paramref name="input"/> to <typeparamref name="T"/>, lazily, as <c>ParsesImplement</c> does for a non-empty sequence.
    /// </summary>
    internal static IEnumerable<T?> ParseEach<T>(IEnumerable<object?> input) => input.Select(static x => x.ParseImplement<T?>());

    /// <inheritdoc cref="ParseEach{T}(IEnumerable{object?})"/>
    internal static IEnumerable<T?> ParseEach<T>(System.Collections.IEnumerable input) => ParseEach<T>(input.Cast<object?>());

    internal static T?[] ToArrayImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)];

    internal static T?[] ToArrayImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)];

    internal static List<T?> ToListImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)];

    internal static List<T?> ToListImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)];

    internal static HashSet<T?> ToHashSetImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)];

    internal static HashSet<T?> ToHashSetImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)];

    /// <summary>
    /// Adds <paramref name="key"/> and <paramref name="value"/>; for a key that is already there, <see cref="Dictionary{TKey, TValue}.Add"/>
    /// throws <see cref="ArgumentException"/> when <paramref name="onDuplicate"/> is <c>null</c>, otherwise the key gets
    /// <paramref name="onDuplicate"/>(stored value, <paramref name="value"/>). An exception from <paramref name="onDuplicate"/> propagates.
    /// </summary>
    internal static void AddOrResolve<TKey, TValue>(Dictionary<TKey, TValue> dictionary, TKey key, TValue value, Func<TValue, TValue, TValue>? onDuplicate) where TKey : notnull
    {
        if (onDuplicate is null)
        {
            dictionary.Add(key, value);
        }
        else if (!dictionary.TryAdd(key, value))
        {
            dictionary[key] = onDuplicate(dictionary[key], value);
        }
    }

    /// <summary>The dictionary of the <typeparamref name="T"/> elements of <paramref name="input"/> (enumerated once), in input order (see <see cref="AddOrResolve"/>).</summary>
    private static Dictionary<TKey, TValue?> ToDictionaryCore<T, TKey, TValue, TK, TV>(IEnumerable<object?> input, Func<T, TK> keySelector, Func<T, TV> elementSelector, Func<TValue?, TValue?, TValue?>? onDuplicate)
        where TKey : unmanaged where TK : unmanaged
    {
        var dict = new Dictionary<TKey, TValue?>();

        foreach (var obj in input)
        {
            if (obj is T item)
            {
                AddOrResolve(dict, keySelector(item).ParseImplement<TKey>(), elementSelector(item).ParseImplement<TValue?>(), onDuplicate);
            }
        }

        return dict;
    }

    internal static Dictionary<TKey, TValue?> ToDictionaryImplement<T, TKey, TValue, TK, TV>(this IEnumerable<object?>? input, Func<T, TK> keySelector, Func<T, TV> elementSelector) where TKey : unmanaged where TK : unmanaged
        => input is null ? [] : ToDictionaryCore<T, TKey, TValue, TK, TV>(input, keySelector, elementSelector, null);

    internal static Dictionary<TKey, TValue?> ToDictionaryImplement<T, TKey, TValue, TK, TV>(this IEnumerable<object?>? input, Func<T, TK> keySelector, Func<T, TV> elementSelector, Func<TValue?, TValue?, TValue?> onDuplicate)
        where TKey : unmanaged where TK : unmanaged
    {
        ArgumentNullException.ThrowIfNull(onDuplicate);

        return input is null ? [] : ToDictionaryCore<T, TKey, TValue, TK, TV>(input, keySelector, elementSelector, onDuplicate);
    }

    internal static ILookup<TKey?, TElement?> ToLookupImplement<T, TKey, TElement, TK, TE>(this IEnumerable<object?>? input, Func<T, TK> keySelector, Func<T, TE> elementSelector) => input is null
        ? Empty<(TKey? Key, TElement? Element)>().ToLookup(p => p.Key, p => p.Element)
        : input.OfType<T>().ToLookup(x => keySelector(x).ParseImplement<TKey?>(), x => elementSelector(x).ParseImplement<TElement?>());
}
