using System.Diagnostics;
using YANLib.Implementation;

namespace YANLib;

/// <summary>
/// Provides methods for generating collections of random values for unmanaged types.
/// </summary>
/// <remarks>
/// This class extends the <see cref="YANRandom"/> class with methods to generate collections of random values
/// for unmanaged types. It supports specifying minimum and maximum values for the generated values, as well as
/// the size of the collection. Each method returns a materialized array: every element is drawn once, so enumerating the result again gives the same values.
/// </remarks>
public static partial class YANRandom
{
    /// <summary>
    /// Generates a collection of random values of the specified unmanaged type within the specified range.
    /// </summary>
    /// <typeparam name="T">The unmanaged type to generate random values for.</typeparam>
    /// <param name="min">The inclusive lower bound of the random values returned. If <c>null</c>, the minimum value for the type is used.</param>
    /// <param name="max">
    /// The exclusive upper bound of the random values returned. If <c>null</c>, the maximum value for the type is used, included for the integer types,
    /// <see cref="DateTime"/> and <see cref="char"/> (as for <see cref="GenerateRandom{T}(object, object)"/>).
    /// </param>
    /// <param name="size">
    /// The number of values to generate. If <c>null</c>, negative, larger than <see cref="int.MaxValue"/> or not a number, the result is empty.
    /// </param>
    /// <returns>An array of <paramref name="size"/> random values of the specified type within the specified range.</returns>
    /// <remarks>
    /// Each value is drawn once, as <see cref="GenerateRandom{T}(object, object)"/> draws it, and the values are returned as an array, so enumerating the result again
    /// gives the same values. Up to 8.x the result was a lazy sequence that drew new values on every enumeration (in parallel for 1,000 or more values).
    /// Not cryptographically secure: do not use it for passwords, tokens, keys or other secrets; use
    /// <see cref="System.Security.Cryptography.RandomNumberGenerator"/> for those.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<T> GenerateRandoms<T>(object? min = null, object? max = null, object? size = null) where T : unmanaged => Implementation.YANRandom.GenerateRandomsImplement<T>(min, max, size);

    /// <summary>
    /// Generates a collection of random values from the specified input collection.
    /// </summary>
    /// <typeparam name="T">The unmanaged type of elements in the collection.</typeparam>
    /// <param name="input">The source collection to select random values from. If <c>null</c> or empty, returns an empty collection.</param>
    /// <param name="size">
    /// The number of values to generate. If <c>null</c>, negative, larger than <see cref="int.MaxValue"/> or not a number, the result is empty.
    /// </param>
    /// <param name="allowDuplicates">
    /// If <c>true</c>, each value is drawn from the whole input, so the same position can be drawn more than once; otherwise, each position of the input is drawn at
    /// most once. Duplicates are about positions, not values: equal values at two positions of the input can both appear in the result.
    /// </param>
    /// <returns>An array of random values selected from the input collection.</returns>
    /// <remarks>
    /// If <paramref name="allowDuplicates"/> is <c>false</c> and the requested size is larger than the input collection size,
    /// the result will contain all elements from the input collection in random order (a partial Fisher-Yates shuffle of a copy of the input).
    /// The input is enumerated once, and the result is an array, so enumerating it again gives the same values.
    /// Not cryptographically secure: do not use it for passwords, tokens, keys or other secrets; use
    /// <see cref="System.Security.Cryptography.RandomNumberGenerator"/> for those.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<T> GenerateRandoms<T>(this IEnumerable<T>? input, object? size = null, bool allowDuplicates = true) where T : unmanaged => input.GenerateRandomsImplement(size, allowDuplicates);

    /// <summary>
    /// Generates a collection of random values of the specified type from a non-generic collection.
    /// </summary>
    /// <typeparam name="T">The unmanaged type to generate random values for.</typeparam>
    /// <param name="input">The source non-generic collection to select random values from. If <c>null</c> or empty, returns an empty collection.</param>
    /// <param name="size">
    /// The number of values to generate. If <c>null</c>, negative, larger than <see cref="int.MaxValue"/> or not a number, the result is empty.
    /// </param>
    /// <param name="allowDuplicates">
    /// If <c>true</c>, each value is drawn from the whole input, so the same position can be drawn more than once; otherwise, each position of the input is drawn at
    /// most once. Duplicates are about positions, not values: equal values at two positions of the input can both appear in the result.
    /// </param>
    /// <returns>An array of random values of type <typeparamref name="T"/> selected from the input collection.</returns>
    /// <remarks>
    /// This method first casts the non-generic collection to a generic collection of the specified type before selecting random values.
    /// If <paramref name="allowDuplicates"/> is <c>false</c> and the requested size is larger than the input collection size,
    /// the result will contain all elements from the input collection in random order (a partial Fisher-Yates shuffle of a copy of the input).
    /// The input is enumerated once, and the result is an array, so enumerating it again gives the same values.
    /// Not cryptographically secure: do not use it for passwords, tokens, keys or other secrets; use
    /// <see cref="System.Security.Cryptography.RandomNumberGenerator"/> for those.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<T> GenerateRandoms<T>(this System.Collections.IEnumerable? input, object? size = null, bool allowDuplicates = true) where T : unmanaged => input.GenerateRandomsImplement<T>(size, allowDuplicates);
}
