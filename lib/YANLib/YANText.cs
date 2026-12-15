using System.Diagnostics;
using YANLib.Implementation;

namespace YANLib;

/// <summary>
/// Provides extension methods for text manipulation and validation.
/// </summary>
/// <remarks>
/// This class contains methods for common text operations such as formatting, case conversion, and filtering.
/// It provides a fluent API for working with strings and text data.
/// </remarks>
public static partial class YANText
{
    /// <summary>
    /// Converts the specified string to title case.
    /// </summary>
    /// <param name="input">The string to convert. If <c>null</c> or whitespace, returns the input string.</param>
    /// <returns>A new string in title case.</returns>
    /// <remarks>
    /// This method first converts the string to lowercase, then applies the title casing rules of the invariant culture (since 9.0; before, the current culture, so under tr-TR <c>"LINUX"</c> gave <c>"Lınux"</c>).
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static string? Title(this string? input) => input.TitleImplement();

    /// <summary>
    /// Capitalizes the first letter of the specified string and converts the rest to lowercase.
    /// </summary>
    /// <param name="input">The string to capitalize. If <c>null</c> or whitespace, returns the input string.</param>
    /// <returns>A new string with the first letter capitalized and the rest in lowercase.</returns>
    /// <remarks>Uses the invariant culture since 9.0 (before, the current culture, so under tr-TR <c>"IRIS"</c> gave <c>"Irıs"</c>).</remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static string? Capitalize(this string? input) => input.CapitalizeImplement();

    /// <summary>
    /// Removes extra whitespace from the specified string.
    /// </summary>
    /// <param name="input">The string to clean. If <c>null</c> or empty, returns the input string.</param>
    /// <returns>A string with normalized whitespace (trimmed and with consecutive whitespace characters replaced by a single space); the input string itself when nothing changes.</returns>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static string? CleanSpace(this string? input) => input.CleanSpaceImplement();

    /// <summary>
    /// Formats the specified string as a proper name.
    /// </summary>
    /// <param name="input">The string to format. If <c>null</c> or whitespace, returns the input string.</param>
    /// <returns>A new string formatted as a proper name, for example <c>"John Doe"</c> for <c>" john ,DOE. "</c> or <c>"John Q Public"</c> for <c>"john.q.public123"</c>.</returns>
    /// <remarks>
    /// Punctuation and white-space characters (including tabs) separate words; the words are joined with a single space, without a leading or trailing space.
    /// Decimal digits are removed without separating words (<c>"john123doe"</c> gives <c>"Johndoe"</c>). The first character kept in each word is converted to upper case and
    /// the other characters to lower case, using the invariant culture (since 9.0; before, the current culture). Every other character (a symbol, a number that is not a decimal digit such as <c>"½"</c>, or a
    /// control or format character) is kept as part of a word, so a word that starts with one keeps its letters in lower case (<c>"$john"</c> gives <c>"$john"</c>).
    /// The result is empty when every character of the input is punctuation, white space or a decimal digit and the input is not only white space (for example
    /// <c>"..."</c> or <c>" . "</c>); an input that is <c>null</c>, empty or only white space is returned unchanged.
    /// </remarks>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static string? FormatName(this string? input) => input.FormatNameImplement();

    /// <summary>
    /// Filters the specified string to keep only alphabetic characters.
    /// </summary>
    /// <param name="input">The string to filter. If <c>null</c> or empty, returns the input string.</param>
    /// <returns>A string containing only alphabetic characters from the input string; the input string itself when nothing changes.</returns>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static string? FilterAlphabetic(this string? input) => input.FilterAlphabeticImplement();

    /// <summary>
    /// Filters the specified string to keep only numeric characters.
    /// </summary>
    /// <param name="input">The string to filter. If <c>null</c> or empty, returns the input string.</param>
    /// <returns>A string containing only numeric characters from the input string; the input string itself when nothing changes.</returns>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static string? FilterNumber(this string? input) => input.FilterNumberImplement();

    /// <summary>
    /// Filters the specified string to keep only alphanumeric characters.
    /// </summary>
    /// <param name="input">The string to filter. If <c>null</c> or empty, returns the input string.</param>
    /// <returns>A string containing only alphanumeric characters from the input string; the input string itself when nothing changes.</returns>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static string? FilterAlphanumeric(this string? input) => input.FilterAlphanumericImplement();
}
