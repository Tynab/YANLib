using static System.StringSplitOptions;

namespace YANLib.Implementation;

internal static partial class YANObject
{
    #region ValidField

    public static bool IsValidFieldImplement<T>(this string? input) where T : class => input.IsNotNullWhiteSpaceImplement() && typeof(T).GetPropertyImplement(input.Split(' ', RemoveEmptyEntries)[0]) is not null;

    public static bool AllValidFieldsImplement<T>(this IEnumerable<string?>? input) where T : class => input.IsNotEmptyAllImplement(static x => x.IsValidFieldImplement<T>());

    public static bool AnyValidFieldImplement<T>(this IEnumerable<string?>? input) where T : class => input.IsNotNullAnyImplement(static x => x.IsValidFieldImplement<T>());

    #endregion

    #region NotValidField

    public static bool IsNotValidFieldImplement<T>(this string? input) where T : class => !input.IsValidFieldImplement<T>();

    public static bool AllNotValidFieldsImplement<T>(this IEnumerable<string?>? input) where T : class => input.IsNotEmptyAllImplement(static x => x.IsNotValidFieldImplement<T>());

    public static bool AnyNotValidFieldImplement<T>(this IEnumerable<string?>? input) where T : class => input.IsNotNullAnyImplement(static x => x.IsNotValidFieldImplement<T>());

    #endregion

    #region PropertyNames

    /// <summary>
    /// Gets <paramref name="names"/> as a collection that can be read more than once, enumerating it at most once, or <c>null</c> when it is <c>null</c> or
    /// empty. A collection (<see cref="ICollection{T}"/>) is returned as is, so its own <see cref="ICollection{T}.Contains(T)"/> (a set's comparer, say)
    /// still decides which property names match, as with <see cref="Enumerable.Contains{TSource}(IEnumerable{TSource}, TSource)"/>; any other sequence
    /// (a generator, a single-pass source) is copied into an array first.
    /// </summary>
    private static ICollection<string?>? ToPropertyNames(IEnumerable<string?>? names)
    {
        var collection = names as ICollection<string?> ?? names?.ToArray();

        return collection is null || collection.Count is 0 ? null : collection;
    }

    #endregion

    #region AllPropertiesDefault

    internal static bool AllPropertiesDefaultImplement<T>(this T? input) where T : class
    {
        if (input is null)
        {
            return default;
        }

        foreach (var reader in GetCachedReaders(input.GetType()))
        {
            if (!reader.IsDefault(input))
            {
                return false;
            }
        }

        return true;
    }

    internal static bool AllPropertiesDefaultsImplement<T>(this IEnumerable<T?>? input) where T : class => input.IsNotEmptyAllImplement(static x => x.AllPropertiesDefaultImplement());

    internal static bool AllPropertiesDefaultImplement<T>(this T? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || nameList.AllNullWhiteSpaceImplement())
        {
            return false;
        }

        var readers = GetCachedReaders(input.GetType(), nameList);

        if (readers.Length is 0)
        {
            return false;
        }

        foreach (var reader in readers)
        {
            if (!reader.IsDefault(input))
            {
                return false;
            }
        }

        return true;
    }

    internal static bool AllPropertiesDefaultsImplement<T>(this IEnumerable<T?>? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || !nameList.AllNotNullWhiteSpaceImplement())
        {
            return false;
        }

        return input.IsNotEmptyAllImplement(x => x.AllPropertiesDefaultImplement(nameList));
    }

    #endregion

    #region AllPropertiesNotDefault

    internal static bool AllPropertiesNotDefaultImplement<T>(this T? input) where T : class
    {
        if (input is null)
        {
            return default;
        }

        foreach (var reader in GetCachedReaders(input.GetType()))
        {
            if (reader.IsDefault(input))
            {
                return false;
            }
        }

        return true;
    }

    internal static bool AllPropertiesNotDefaultsImplement<T>(this IEnumerable<T?>? input) where T : class => input.IsNotEmptyAllImplement(static x => x.AllPropertiesNotDefaultImplement());

    internal static bool AllPropertiesNotDefaultImplement<T>(this T? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || nameList.AllNullWhiteSpaceImplement())
        {
            return false;
        }

        var readers = GetCachedReaders(input.GetType(), nameList);

        if (readers.Length is 0)
        {
            return false;
        }

        foreach (var reader in readers)
        {
            if (reader.IsDefault(input))
            {
                return false;
            }
        }

        return true;
    }

    internal static bool AllPropertiesNotDefaultsImplement<T>(this IEnumerable<T?>? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || !nameList.AllNotNullWhiteSpaceImplement())
        {
            return false;
        }

        return input.IsNotEmptyAllImplement(x => x.AllPropertiesNotDefaultImplement(nameList));
    }

    #endregion

    #region AnyPropertiesDefault

    internal static bool AnyPropertiesDefaultImplement<T>(this T? input) where T : class
    {
        if (input is null)
        {
            return default;
        }

        foreach (var reader in GetCachedReaders(input.GetType()))
        {
            if (reader.IsDefault(input))
            {
                return true;
            }
        }

        return false;
    }

    internal static bool AnyPropertiesDefaultsImplement<T>(this IEnumerable<T?>? input) where T : class => input.IsNotNullAnyImplement(static x => x.AnyPropertiesDefaultImplement());

    internal static bool AnyPropertiesDefaultImplement<T>(this T? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || nameList.AllNullWhiteSpaceImplement())
        {
            return false;
        }

        foreach (var reader in GetCachedReaders(input.GetType(), nameList))
        {
            if (reader.IsDefault(input))
            {
                return true;
            }
        }

        return false;
    }

    internal static bool AnyPropertiesDefaultsImplement<T>(this IEnumerable<T?>? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || !nameList.AllNotNullWhiteSpaceImplement())
        {
            return false;
        }

        return input.IsNotNullAnyImplement(x => x.AnyPropertiesDefaultImplement(nameList));
    }

    #endregion

    #region AnyPropertiesNotDefault

    internal static bool AnyPropertiesNotDefaultImplement<T>(this T? input) where T : class
    {
        if (input is null)
        {
            return default;
        }

        foreach (var reader in GetCachedReaders(input.GetType()))
        {
            if (!reader.IsDefault(input))
            {
                return true;
            }
        }

        return false;
    }

    internal static bool AnyPropertiesNotDefaultsImplement<T>(this IEnumerable<T?>? input) where T : class => input.IsNotNullAnyImplement(static x => x.AnyPropertiesNotDefaultImplement());

    internal static bool AnyPropertiesNotDefaultImplement<T>(this T? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || nameList.AllNullWhiteSpaceImplement())
        {
            return false;
        }

        foreach (var reader in GetCachedReaders(input.GetType(), nameList))
        {
            if (!reader.IsDefault(input))
            {
                return true;
            }
        }

        return false;
    }

    internal static bool AnyPropertiesNotDefaultsImplement<T>(this IEnumerable<T?>? input, IEnumerable<string?>? names) where T : class
    {
        if (input is null || ToPropertyNames(names) is not { } nameList || !nameList.AllNotNullWhiteSpaceImplement())
        {
            return false;
        }

        return input.IsNotNullAnyImplement(x => x.AnyPropertiesNotDefaultImplement(nameList));
    }

    #endregion
}
