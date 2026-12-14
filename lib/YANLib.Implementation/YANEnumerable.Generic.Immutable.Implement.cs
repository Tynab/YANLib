using System.Collections.Immutable;
using static System.Collections.Immutable.ImmutableSortedDictionary;

namespace YANLib.Implementation;

internal static partial class YANEnumerable
{
    internal static ImmutableArray<T> ToImmutableArrayImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableArray<T> ToImmutableArrayImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableList<T> ToImmutableListImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableList<T> ToImmutableListImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableHashSet<T> ToImmutableHashSetImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableHashSet<T> ToImmutableHashSetImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableDictionary<TKey, TValue?> ToImmutableDictionaryImplement<T, TKey, TValue, TK, TV>(this IEnumerable<object?>? input, Func<T, TK> keySelector, Func<T, TV> elementSelector) where TKey : unmanaged where TK : unmanaged
        => input is null ? ImmutableDictionary<TKey, TValue?>.Empty : ToImmutableDictionaryCore(ToDictionaryCore<T, TKey, TValue, TK, TV>(input, keySelector, elementSelector, null));

    internal static ImmutableDictionary<TKey, TValue?> ToImmutableDictionaryImplement<T, TKey, TValue, TK, TV>(
        this IEnumerable<object?>? input,
        Func<T, TK> keySelector,
        Func<T, TV> elementSelector,
        Func<TValue?, TValue?, TValue?> onDuplicate
    ) where TKey : unmanaged where TK : unmanaged
    {
        ArgumentNullException.ThrowIfNull(onDuplicate);

        return input is null ? ImmutableDictionary<TKey, TValue?>.Empty : ToImmutableDictionaryCore(ToDictionaryCore<T, TKey, TValue, TK, TV>(input, keySelector, elementSelector, onDuplicate));
    }

    internal static ImmutableStack<T> ToImmutableStackImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : ToImmutableStackCore<T>(input, ParseEach<T>(input)!);

    internal static ImmutableStack<T> ToImmutableStackImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : ToImmutableStackCore<T>(input, ParseEach<T>(input)!);

    /// <summary>
    /// Builds the stack of <paramref name="items"/> (the parsed elements of <paramref name="input"/>, enumerated once). A source that is itself an
    /// <see cref="ImmutableStack{T}"/> enumerates from its top, so its order is kept: its top becomes the top of the result. Any other source is pushed
    /// in order, so its last element becomes the top.
    /// </summary>
    private static ImmutableStack<T> ToImmutableStackCore<T>(object input, IEnumerable<T> items)
    {
        T[] array = [.. items];

        if (input.GetType() is { IsGenericType: true } type && type.GetGenericTypeDefinition() == typeof(ImmutableStack<>))
        {
            Array.Reverse(array);
        }

        return ImmutableStack.Create(array);
    }

    internal static ImmutableQueue<T> ToImmutableQueueImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableQueue<T> ToImmutableQueueImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableSortedSet<T> ToImmutableSortedSetImplement<T>(this IEnumerable<object?>? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableSortedSet<T> ToImmutableSortedSetImplement<T>(this System.Collections.IEnumerable? input) => input is null ? [] : [.. ParseEach<T>(input)!];

    internal static ImmutableSortedDictionary<TKey, TValue?> ToImmutableSortedDictionaryImplement<T, TKey, TValue, TK, TV>(this IEnumerable<object?>? input, Func<T, TK> keySelector, Func<T, TV> elementSelector) where TKey : unmanaged where TK : unmanaged
        => input is null ? ImmutableSortedDictionary<TKey, TValue?>.Empty : ToImmutableSortedDictionaryCore(ToDictionaryCore<T, TKey, TValue, TK, TV>(input, keySelector, elementSelector, null));

    internal static ImmutableSortedDictionary<TKey, TValue?> ToImmutableSortedDictionaryImplement<T, TKey, TValue, TK, TV>(
        this IEnumerable<object?>? input,
        Func<T, TK> keySelector,
        Func<T, TV> elementSelector,
        Func<TValue?, TValue?, TValue?> onDuplicate
    ) where TKey : unmanaged where TK : unmanaged
    {
        ArgumentNullException.ThrowIfNull(onDuplicate);

        return input is null ? ImmutableSortedDictionary<TKey, TValue?>.Empty : ToImmutableSortedDictionaryCore(ToDictionaryCore<T, TKey, TValue, TK, TV>(input, keySelector, elementSelector, onDuplicate));
    }

    private static ImmutableDictionary<TKey, TValue> ToImmutableDictionaryCore<TKey, TValue>(Dictionary<TKey, TValue> dictionary) where TKey : notnull
        => dictionary.Count is 0 ? ImmutableDictionary<TKey, TValue>.Empty : ImmutableDictionary.CreateRange(dictionary);

    private static ImmutableSortedDictionary<TKey, TValue> ToImmutableSortedDictionaryCore<TKey, TValue>(Dictionary<TKey, TValue> dictionary) where TKey : notnull
        => dictionary.Count is 0 ? ImmutableSortedDictionary<TKey, TValue>.Empty : CreateRange(dictionary);
}
