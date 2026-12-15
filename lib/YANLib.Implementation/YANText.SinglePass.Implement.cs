using System.Diagnostics.CodeAnalysis;

namespace YANLib.Implementation;

// Helpers that read a sequence once. The collection helpers of YANText, YANJson and YANDateTime used to call Any() before
// enumerating the input again, so a source that can be read only once (BlockingCollection.GetConsumingEnumerable(), a
// network stream, a generator with side effects) lost its first element: new BlockingCollection(...).GetConsumingEnumerable()
// .Lowers() with "A", "B" returned only "b".
internal static partial class YANText
{
    #region Private

    // The elements of source, read through an enumerator that has already read the first element: the first enumeration
    // continues that enumerator, so source is enumerated only once in total for it; a later enumeration enumerates source again,
    // like any other deferred LINQ query. If the sequence is never enumerated, the started enumerator is not disposed.
    private sealed class StartedSequence<T>(IEnumerable<T> source, IEnumerator<T> started) : IEnumerable<T>
    {
        private IEnumerator<T>? _started = started;

        public IEnumerator<T> GetEnumerator()
        {
            var started = Interlocked.Exchange(ref _started, null);

            return started is null ? source.GetEnumerator() : Continue(started);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

        private static IEnumerator<T> Continue(IEnumerator<T> started)
        {
            using (started)
            {
                yield return started.Current;

                while (started.MoveNext())
                {
                    yield return started.Current;
                }
            }
        }
    }

    // The char EqualsIgnoreCase collection helpers: null for a null or empty input, otherwise whether every element equals the
    // first one (AllEqualToFirstSinglePass) or whether two elements are equal (HasDuplicateSinglePass), after fold (upper-case
    // invariant, as the scalar char EqualsIgnoreCase). One enumeration, which stops as soon as the answer is known.
    private static bool? AllEqualToFirstSinglePass<T>(IEnumerable<T>? input, Func<T, T> fold)
    {
        if (input is null)
        {
            return null;
        }

        using var enumerator = input.GetEnumerator();

        if (!enumerator.MoveNext())
        {
            return null;
        }

        var first = fold(enumerator.Current);

        while (enumerator.MoveNext())
        {
            if (!EqualityComparer<T>.Default.Equals(first, fold(enumerator.Current)))
            {
                return false;
            }
        }

        return true;
    }

    private static bool? HasDuplicateSinglePass<T>(IEnumerable<T>? input, Func<T, T> fold)
    {
        if (input is null)
        {
            return null;
        }

        var seen = new HashSet<T>();
        var isEmpty = true;

        foreach (var item in input)
        {
            isEmpty = false;

            if (!seen.Add(fold(item)))
            {
                return true;
            }
        }

        return isEmpty ? null : false;
    }

    #endregion

    // Whether input has at least one element, reading at most that element: a collection whose count is known is not read
    // at all. When it returns true, source yields the elements of input, and its first enumeration goes on from the element
    // already read instead of enumerating input a second time.
    internal static bool TryStartSinglePassImplement<T>([NotNullWhen(true)] this IEnumerable<T>? input, [NotNullWhen(true)] out IEnumerable<T>? source)
    {
        source = null;

        if (input is null)
        {
            return false;
        }

        if (input.TryGetNonEnumeratedCount(out var count))
        {
            if (count is 0)
            {
                return false;
            }

            source = input;

            return true;
        }

        var enumerator = input.GetEnumerator();

        try
        {
            if (!enumerator.MoveNext())
            {
                enumerator.Dispose();

                return false;
            }
        }
        catch
        {
            enumerator.Dispose();

            throw;
        }

        source = new StartedSequence<T>(input, enumerator);

        return true;
    }

    // Whether input has at least one element and predicate holds for every element, in one enumeration that stops at the
    // first element for which predicate is false.
    internal static bool IsNotEmptyAndAllSinglePassImplement<T>(this IEnumerable<T>? input, Func<T, bool> predicate)
    {
        if (input is null)
        {
            return false;
        }

        var isEmpty = true;

        foreach (var item in input)
        {
            if (!predicate(item))
            {
                return false;
            }

            isEmpty = false;
        }

        return !isEmpty;
    }

    // Whether predicate holds for some element of input (false for a null or empty input), in one enumeration.
    internal static bool AnySinglePassImplement<T>(this IEnumerable<T>? input, Func<T, bool> predicate) => input is not null && input.Any(predicate);
}
