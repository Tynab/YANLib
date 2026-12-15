using System.Diagnostics;

namespace YANLib;

/// <summary>
/// Provides methods for generating collections of random nullable values.
/// </summary>
/// <remarks>
/// This class extends the <see cref="YANRandom"/> class with methods to generate collections of random nullable values.
/// It supports specifying the size of the collection; the result is a materialized array.
/// </remarks>
public static partial class YANRandom
{
    /// <summary>
    /// Generates a collection of random nullable values of the specified type.
    /// </summary>
    /// <typeparam name="T">The type to generate random nullable values for.</typeparam>
    /// <param name="size">
    /// The number of values to generate. If <c>null</c>, negative, larger than <see cref="int.MaxValue"/> or not a number, the result is empty.
    /// </param>
    /// <returns>An array of <paramref name="size"/> random non-null values of the specified type.</returns>
    /// <remarks>
    /// Each value is drawn once, as <see cref="GenerateRandom{T}()"/> draws it, and the values are returned as an array, so enumerating the result again gives the same
    /// values. Up to 8.x the result was a lazy sequence that drew new values on every enumeration (in parallel for 1,000 or more values).
    /// Not cryptographically secure: do not use it for passwords, tokens, keys or other secrets; use
    /// <see cref="System.Security.Cryptography.RandomNumberGenerator"/> for those.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static IEnumerable<T?> GenerateRandoms<T>(object? size = null) => Implementation.YANRandom.GenerateRandomsImplement<T>(size);
}
