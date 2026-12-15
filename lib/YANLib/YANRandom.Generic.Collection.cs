using System.Diagnostics;
using YANLib.Implementation;

namespace YANLib;

/// <summary>
/// Provides extension methods for generating collections of random values from collections of objects.
/// </summary>
/// <remarks>
/// This partial class extends the <see cref="YANRandom"/> class with methods to generate collections of random values
/// of unmanaged types from collections of objects. These methods first parse the objects to the specified
/// type before selecting random values, providing a convenient way to work with heterogeneous collections.
/// The result is a materialized array.
/// </remarks>
public static partial class YANRandom
{
    /// <summary>
    /// Generates a collection of random values of the specified type from a collection of objects.
    /// </summary>
    /// <typeparam name="T">The unmanaged type to generate random values for.</typeparam>
    /// <param name="input">The source collection of objects to select and convert to random values. If <c>null</c> or empty, returns an empty collection.</param>
    /// <param name="size">
    /// The number of values to generate. If <c>null</c>, negative, larger than <see cref="int.MaxValue"/> or not a number, the result is empty.
    /// </param>
    /// <param name="allowDuplicates">
    /// If <c>true</c>, each value is drawn from the whole input, so the same position can be drawn more than once; otherwise, each position of the input is drawn at
    /// most once. Duplicates are about positions, not values: equal values at two positions of the input can both appear in the result.
    /// </param>
    /// <returns>An array of random values of type <typeparamref name="T"/> selected from the input collection.</returns>
    /// <remarks>
    /// This method first parses the objects in the input collection to the specified type before selecting random values.
    /// If <paramref name="allowDuplicates"/> is <c>false</c> and the requested size is larger than the input collection size,
    /// the result will contain all elements from the input collection in random order (a partial Fisher-Yates shuffle of a copy of the input).
    /// The input is enumerated once, and the result is an array, so enumerating it again gives the same values.
    /// Not cryptographically secure: do not use it for passwords, tokens, keys or other secrets; use
    /// <see cref="System.Security.Cryptography.RandomNumberGenerator"/> for those.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<T> GenerateRandoms<T>(this IEnumerable<object?>? input, object? size = null, bool allowDuplicates = true) where T : unmanaged => input.GenerateRandomsImplement<T>(size, allowDuplicates);
}
