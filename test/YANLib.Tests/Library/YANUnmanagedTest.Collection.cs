using System.Collections;
using System.Globalization;

namespace YANLib.Tests.Library;

public partial class YANUnmanagedTest
{
    #region Parses

    [Fact]
    public void Parses_NullEnumerable_ReturnsNull_Collection()
    {
        // Arrange
        IEnumerable<object?>? input = null;

        // Act
        var result = input.Parses<int>();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Parses_EmptyEnumerable_ReturnsNull_Collection()
    {
        // Arrange
        var input = Array.Empty<object?>();

        // Act
        var result = input.Parses<int>();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Parses_ValidIntInputs_ReturnsIntValues_Collection()
    {
        // Arrange
        var input = new object?[] { "123", "456", "789" };
        var expected = new int[] { 123, 456, 789 };

        // Act
        var result = input.Parses<int>()?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_MixedValidAndInvalidInputs_UsesDefaultValue_Collection()
    {
        // Arrange
        var input = new object?[] { "123", "not a number", "789" };
        var expected = new int[] { 123, 42, 789 };
        var defaultValue = 42;

        // Act
        var result = input.Parses<int>(defaultValue)?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_NullValues_UsesDefaultValue_Collection()
    {
        // Arrange
        var input = new object?[] { "123", null, "789" };
        var expected = new int[] { 123, 42, 789 };
        var defaultValue = 42;

        // Act
        var result = input.Parses<int>(defaultValue)?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_DateTimeWithFormat_UsesFormat_Collection()
    {
        // Arrange
        var input = new object?[] { "15/06/2023", "20/07/2023", "25/12/2023" };

        var expected = new DateTime[]
        {
            new(2023, 6, 15),
            new(2023, 7, 20),
            new(2023, 12, 25)
        };

        string[] format = ["dd/MM/yyyy"];

        // Act
        var result = input.Parses<DateTime>(null, format)?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_EnumInputs_ReturnsEnumValues_Collection()
    {
        // Arrange
        var input = new object?[] { "Monday", "Tuesday", "Wednesday" };
        var expected = new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday };

        // Act
        var result = input.Parses<DayOfWeek>()?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_IEnumerableOverload_ReturnsValues_Collection()
    {
        // Arrange
        ArrayList input = ["123", "456", "789"];
        var expected = new int[] { 123, 456, 789 };

        // Act
        var result = input.Parses<int>()?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_NullIEnumerable_ReturnsNull_Collection()
    {
        // Arrange
        ArrayList? input = null;

        // Act
        var result = input.Parses<int>();

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void Parses_ParamsFormatOverload_UsesFormat_Collection()
    {
        // Arrange
        var input = new object?[] { "15/06/2023", "20/07/2023" };

        var expected = new DateTime[]
        {
            new(2023, 6, 15),
            new(2023, 7, 20)
        };

        // Act
        var result = input.Parses<DateTime>(null, "dd/MM/yyyy")?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_IEnumerableWithParamsFormat_UsesFormat_Collection()
    {
        // Arrange
        ArrayList input = ["15/06/2023", "20/07/2023"];

        var expected = new DateTime[]
        {
            new(2023, 6, 15),
            new(2023, 7, 20)
        };

        // Act
        var result = input.Parses<DateTime>(null, "dd/MM/yyyy")?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_BoolInputs_ReturnsBoolValues_Collection()
    {
        // Arrange
        var input = new object?[] { "true", "false", "true" };
        var expected = new bool[] { true, false, true };

        // Act
        var result = input.Parses<bool>()?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_GuidInputs_ReturnsGuidValues_Collection()
    {
        // Arrange
        var guid1 = Guid.NewGuid();
        var guid2 = Guid.NewGuid();
        var input = new object?[] { guid1.ToString(), guid2.ToString() };
        var expected = new Guid[] { guid1, guid2 };

        // Act
        var result = input.Parses<Guid>()?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_TimeSpanInputs_ReturnsTimeSpanValues_Collection()
    {
        // Arrange
        var input = new object?[] { "01:30:45", "02:15:30", "03:45:10" };

        var expected = new TimeSpan[]
        {
            new(1, 30, 45),
            new(2, 15, 30),
            new(3, 45, 10)
        };

        // Act
        var result = input.Parses<TimeSpan>()?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parses_ParamsOverload_ReturnsValues_Collection()
    {
        // Act
        var result = YANUnmanaged.Parses<int?>("123", "456", "789").Parses<int>()?.ToArray();

        // Assert
        Assert.NotNull(result);
        Assert.Equal([123, 456, 789], result);
    }

    [Fact]
    public void Parses_MixedTypes_HandlesEachAppropriately_Collection()
    {
        // Arrange
        var guid = Guid.NewGuid();

        var input = new object?[]
        {
            "123",
            "true",
            "2023-06-15",
            "Monday",
            guid.ToString(),
            "not valid",
            null
        };

        var defaultValue = 42;

        // Act
        var intResults = input.Parses<int>(defaultValue)?.ToArray();
        var boolResults = input.Parses<bool>(false)?.ToArray();
        var dateResults = input.Parses<DateTime>(new DateTime(2000, 1, 1))?.ToArray();
        var enumResults = input.Parses<DayOfWeek>(DayOfWeek.Friday)?.ToArray();
        var guidResults = input.Parses<Guid>(Guid.Empty)?.ToArray();

        // Assert
        Assert.NotNull(intResults);
        Assert.Equal([123, 42, 42, 42, 42, 42, 42], intResults);

        Assert.NotNull(boolResults);
        Assert.Equal([false, true, false, false, false, false, false], boolResults);

        Assert.NotNull(dateResults);
        var defaultDate = new DateTime(2000, 1, 1);
        Assert.Equal([defaultDate, defaultDate, new DateTime(2023, 6, 15), defaultDate, defaultDate, defaultDate, defaultDate], dateResults);

        Assert.NotNull(enumResults);
        Assert.Equal([(DayOfWeek)123, DayOfWeek.Friday, DayOfWeek.Friday, DayOfWeek.Monday, DayOfWeek.Friday, DayOfWeek.Friday, DayOfWeek.Friday], enumResults);

        Assert.NotNull(guidResults);
        Assert.Equal([Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, guid, Guid.Empty, Guid.Empty], guidResults);
    }

    [Fact]
    public void Parses_NullDictionary_ReturnsEmptyDictionary_Collection()
    {
        // Arrange
        IDictionary<object, object?>? input = null;

        // Act
        var result = input.Parses<int, string>();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void Parses_EmptyDictionary_ReturnsEmptyDictionary_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>();

        // Act
        var result = input.Parses<int, string>();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void Parses_ValidIntStringDictionary_ReturnsIntStringDictionary_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "Value1" },
            { "2", "Value2" },
            { "3", "Value3" }
        };

        // Act
        var result = input.Parses<int, string>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Equal("Value1", result[1]);
        Assert.Equal("Value2", result[2]);
        Assert.Equal("Value3", result[3]);
    }

    [Fact]
    public void Parses_MixedKeyTypes_ParsesKeysCorrectly_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "Value1" },
            { 2, "Value2" },
            { "3.5", "Value3" },
            { "4.0", "Value4" }
        };

        // Act
        var result = input.Parses<int, string>();

        // Assert ("3.5" has a fractional part, a failed parse (0) like "3.5".Parse<int>() since 9.0; 8.x floored it to 3)
        Assert.NotNull(result);
        Assert.Equal(4, result.Count);
        Assert.Equal("Value1", result[1]);
        Assert.Equal("Value2", result[2]);
        Assert.Equal("Value3", result[0]);
        Assert.Equal("Value4", result[4]);
    }

    [Fact]
    public void Parses_MixedValueTypes_ParsesValuesCorrectly_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "100" },
            { "2", 200 },
            { "3", "300.5" },
            { "4", "400.0" }
        };

        // Act
        var result = input.Parses<int, int>();

        // Assert ("300.5" has a fractional part, a failed parse (0) since 9.0; 8.x floored it to 300)
        Assert.NotNull(result);
        Assert.Equal(4, result.Count);
        Assert.Equal(100, result[1]);
        Assert.Equal(200, result[2]);
        Assert.Equal(0, result[3]);
        Assert.Equal(400, result[4]);
    }

    [Fact]
    public void Parses_NullValues_HandlesNullValuesCorrectly_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "Value1" },
            { "2", null },
            { "3", "Value3" }
        };

        // Act
        var result = input.Parses<int, string>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Equal("Value1", result[1]);
        Assert.Null(result[2]);
        Assert.Equal("Value3", result[3]);
    }

    [Fact]
    public void Parses_InvalidKeyValues_HandlesDefaultValues_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "not a number", "Value1" },
            { "2", "Value2" },
            { new object(), "Value3" }
        };

        // Act
        var exception = Assert.Throws<ArgumentException>(input.Parses<int, string>);

        // Assert
        Assert.Contains("An item with the same key has already been added", exception.Message);
    }

    // Pins the XML remark: a value that cannot be parsed becomes default(TValue), which is null only for a reference or nullable value type.
    [Fact]
    public void Parses_UnparsableValues_ReturnDefaultOfValueType_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "abc" },
            { "2", "3" }
        };

        // Act
        var result = input.Parses<int, int>();
        var nullableResult = input.Parses<int, int?>();

        // Assert
        Assert.Equal(new Dictionary<int, int> { { 1, 0 }, { 2, 3 } }, result);
        Assert.Equal(new Dictionary<int, int?> { { 1, null }, { 2, 3 } }, nullableResult);
    }

    [Fact]
    public void Parses_DateTimeKeys_ParsesKeysCorrectly_Collection()
    {
        // Arrange
        var date1 = new DateTime(2023, 1, 1);
        var date2 = new DateTime(2023, 2, 1);

        var input = new Dictionary<object, object?>
        {
            { "2023-01-01", "January" },
            { date2, "February" }
        };

        // Act
        var result = input.Parses<DateTime, string>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("January", result[date1]);
        Assert.Equal("February", result[date2]);
    }

    [Fact]
    public void Parses_EnumValues_ParsesValuesCorrectly_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "Monday" },
            { "2", DayOfWeek.Tuesday },
            { "3", "Wednesday" }
        };

        // Act
        var result = input.Parses<int, DayOfWeek>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Equal(DayOfWeek.Monday, result[1]);
        Assert.Equal(DayOfWeek.Tuesday, result[2]);
        Assert.Equal(DayOfWeek.Wednesday, result[3]);
    }

    [Fact]
    public void Parses_DuplicateKeys_ThrowsArgumentException_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "Original" },
            { 1, "Duplicate" }
        };

        // Act
        var exception = Assert.Throws<ArgumentException>(input.Parses<int, string>);

        // Assert
        Assert.Contains("An item with the same key has already been added", exception.Message);
    }

    [Fact]
    public void Parses_DuplicateKeysWithOnDuplicate_ResolvesInEnumerationOrder_Collection()
    {
        // Arrange ("1" and 1 parse to the same int key, and so do "3.0" and 3.0; "3.7" and "x" both fail and become 0)
        var input = new Dictionary<object, object?>
        {
            { "1", "first" },
            { 1, "second" },
            { "3.0", "a" },
            { 3.0, "b" },
            { "5", "single" },
            { "3.7", "c" },
            { "x", "d" }
        };

        // Act
        var (keepFirst, keepLast, merged) = WithCulture(CultureInfo.InvariantCulture, () => (
            input.Parses<int, string>(static (stored, _) => stored),
            input.Parses<int, string>(static (_, incoming) => incoming),
            input.Parses<int, string>(static (stored, incoming) => stored + "+" + incoming)));

        // Assert
        Assert.Equal(new Dictionary<int, string?> { { 1, "first" }, { 3, "a" }, { 5, "single" }, { 0, "c" } }, keepFirst);
        Assert.Equal(new Dictionary<int, string?> { { 1, "second" }, { 3, "b" }, { 5, "single" }, { 0, "d" } }, keepLast);
        Assert.Equal(new Dictionary<int, string?> { { 1, "first+second" }, { 3, "a+b" }, { 5, "single" }, { 0, "c+d" } }, merged);
    }

    [Fact]
    public void Parses_OnDuplicate_ReceivesParsedValues_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "7", "10" },
            { 7L, 5 },
            { 7.0, "x" }
        };

        var calls = new List<(int? Stored, int? Incoming)>();

        // Act (values are parsed before the resolver sees them; "x" is null for int?)
        var result = input.Parses<int, int?>((stored, incoming) =>
        {
            calls.Add((stored, incoming));

            return (stored ?? 0) + (incoming ?? 0);
        });

        // Assert
        Assert.Equal([(10, 5), (15, null)], calls);
        Assert.Equal(new Dictionary<int, int?> { { 7, 15 } }, result);
    }

    [Fact]
    public void Parses_OnDuplicateWithoutCollision_IsNotCalled_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "a" },
            { "2", "b" }
        };

        var called = false;

        // Act
        var result = input.Parses<int, string>((stored, _) =>
        {
            called = true;

            return stored;
        });
        var nullResult = ((IDictionary<object, object?>?)null).Parses<int, string>(static (stored, _) => stored);
        var emptyResult = new Dictionary<object, object?>().Parses<int, string>(static (stored, _) => stored);

        // Assert
        Assert.False(called);
        Assert.Equal(new Dictionary<int, string?> { { 1, "a" }, { 2, "b" } }, result);
        Assert.Empty(nullResult);
        Assert.Empty(emptyResult);
    }

    [Fact]
    public void Parses_OnDuplicateThrows_ExceptionPropagates_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?>
        {
            { "1", "a" },
            { 1, "b" }
        };

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => input.Parses<int, string>(static (_, _) => throw new InvalidOperationException("conflict")));

        // Assert
        Assert.Equal("conflict", exception.Message);
    }

    [Fact]
    public void Parses_OnDuplicateKeysEqualUnderDefaultComparer_CallsOnDuplicate_Collection()
    {
        // Arrange (two keys that the input's own comparer keeps apart but object.Equals does not, two "1" strings or two boxes of 1 under
        // ReferenceEqualityComparer: 8.4.0 before this change copied the input under the default comparer first, so they threw ArgumentException
        // before onDuplicate was called)
        var input = new Dictionary<object, object?>(ReferenceEqualityComparer.Instance)
        {
            { new string('1', 1), "a" },
            { new string('1', 1), "b" }
        };

        var boxes = new Dictionary<object, object?>(ReferenceEqualityComparer.Instance)
        {
            { 1, "a" },
            { 1, "b" },
            { "2", "c" }
        };

        var calls = new List<(string? Stored, string? Incoming)>();

        // Act
        var keepLast = input.Parses<int, string>((stored, incoming) =>
        {
            calls.Add((stored, incoming));

            return incoming;
        });
        var keepFirst = boxes.Parses<int, string>((stored, incoming) =>
        {
            calls.Add((stored, incoming));

            return stored;
        });

        // Assert (in the enumeration order of the input, which is left unchanged)
        Assert.Equal(new Dictionary<int, string?> { { 1, "b" } }, keepLast);
        Assert.Equal(new Dictionary<int, string?> { { 1, "a" }, { 2, "c" } }, keepFirst);
        Assert.Equal([("a", "b"), ("a", "b")], calls);
        Assert.Equal((2, 3), (input.Count, boxes.Count));
    }

    [Fact]
    public void Parses_KeysEqualUnderDefaultComparer_ThrowsArgumentException_Collection()
    {
        // pin: without onDuplicate the input is still copied under the default comparer before its keys are parsed, as in 8.3.3, so two keys that
        // its own comparer keeps apart but object.Equals does not (two "1" strings, or two boxes of 1, under ReferenceEqualityComparer) throw
        // ArgumentException from that copy
        // Arrange
        var input = new Dictionary<object, object?>(ReferenceEqualityComparer.Instance)
        {
            { new string('1', 1), "a" },
            { new string('1', 1), "b" }
        };

        var boxes = new Dictionary<object, object?>(ReferenceEqualityComparer.Instance)
        {
            { 1, "a" },
            { 1, "b" }
        };

        // Act
        var exception = Assert.Throws<ArgumentException>(() => input.Parses<int, string>());
        var boxesException = Assert.Throws<ArgumentException>(() => boxes.Parses<int, string>());

        // Assert
        Assert.Contains("An item with the same key has already been added", exception.Message);
        Assert.Contains("An item with the same key has already been added", boxesException.Message);
        Assert.Null(exception.ParamName);
        Assert.Null(boxesException.ParamName);
    }

    [Fact]
    public void Parses_OnDuplicateNullKeyOfCustomDictionary_IsParsedLikeAnUnparsableKey_Collection()
    {
        // Arrange (only a custom IDictionary can hold a null key; 8.4.0 before this change threw ArgumentNullException from the copy, as the
        // overload without onDuplicate still does)
        var input = new EntriesDictionary(new(null!, "n"), new(0, "z"));
        var calls = new List<(string? Stored, string? Incoming)>();

        // Act
        var result = input.Parses<int, string>((stored, incoming) =>
        {
            calls.Add((stored, incoming));

            return incoming;
        });
        var exception = Assert.Throws<ArgumentNullException>(() => input.Parses<int, string>());

        // Assert
        Assert.Equal(new Dictionary<int, string?> { { 0, "z" } }, result);
        Assert.Equal([("n", "z")], calls);
        Assert.Equal("key", exception.ParamName);
    }

    [Fact]
    public void Parses_NullOnDuplicate_ThrowsArgumentNullException_Collection()
    {
        // Arrange
        var input = new Dictionary<object, object?> { { "1", "a" } };

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => input.Parses<int, string>(null!));
        var nullInputException = Assert.Throws<ArgumentNullException>(static () => ((IDictionary<object, object?>?)null).Parses<int, string>(null!));

        // Assert
        Assert.Equal("onDuplicate", exception.ParamName);
        Assert.Equal("onDuplicate", nullInputException.ParamName);
    }

    [Fact]
    public void Parses_ComplexTypes_HandlesComplexTypesCorrectly_Collection()
    {
        // Arrange
        var guid1 = Guid.NewGuid();
        var guid2 = Guid.NewGuid();

        var input = new Dictionary<object, object?>
        {
            { "2023-01-01", guid1.ToString() },
            { "2023-02-01", guid2 }
        };

        // Act
        var result = input.Parses<DateTime, Guid>();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(guid1, result[new DateTime(2023, 1, 1)]);
        Assert.Equal(guid2, result[new DateTime(2023, 2, 1)]);
    }

    #endregion

    #region ParsesWith

    [Fact]
    public void ParsesWith_InvariantProviderUnderGermanCulture_ParsesEveryElement_Collection()
    {
        // Arrange
        var input = new List<object?> { "1.5", "-2.25", "abc", null, 3 };
        var nonGeneric = new ArrayList(input);

        // Act (enumerated under de-DE, so the provider, not the current culture, decides)
        var results = WithCulture(new CultureInfo("de-DE"), () => new
        {
            Generic = input.ParsesWith<double>(CultureInfo.InvariantCulture, -1d)?.ToList(),
            GenericEnumerableFormat = input.ParsesWith<double>(CultureInfo.InvariantCulture, -1d, (IEnumerable<string?>?)null)?.ToList(),
            NonGeneric = nonGeneric.ParsesWith<double>(CultureInfo.InvariantCulture, -1d)?.ToList(),
            NonGenericEnumerableFormat = nonGeneric.ParsesWith<double>(CultureInfo.InvariantCulture, -1d, (IEnumerable<string?>?)null)?.ToList(),
            Existing = input.Parses<double>(-1d)?.ToList()
        });

        // Assert
        List<double> expected = [1.5, -2.25, -1, -1, 3];

        Assert.Equal(expected, results.Generic);
        Assert.Equal(expected, results.GenericEnumerableFormat);
        Assert.Equal(expected, results.NonGeneric);
        Assert.Equal(expected, results.NonGenericEnumerableFormat);
        Assert.Equal(expected, results.Existing);
    }

    [Fact]
    public void ParsesWith_DateTimeFormats_AreMatchedWithInvariantCulture_Collection()
    {
        // Arrange
        var input = new List<object?> { "13/12/2025", "13.12.2025" };
        var fallback = new DateTime(1999, 9, 9);

        // Act
        var (generic, nonGeneric) = WithCulture(new CultureInfo("de-DE"), () => (input.ParsesWith<DateTime>(new CultureInfo("de-DE"), fallback, "dd/MM/yyyy")?.ToList(), new ArrayList(input).ParsesWith<DateTime>(new CultureInfo("de-DE"), fallback, new List<string?> { "dd/MM/yyyy" })?.ToList()));

        // Assert
        Assert.Equal([new DateTime(2025, 12, 13), fallback], generic);
        Assert.Equal([new DateTime(2025, 12, 13), fallback], nonGeneric);
    }

    [Fact]
    public void Parses_StringDefaultValueNotMatchingFormat_FallsBackToGeneralParse_Collection()
    {
        // Arrange
        var input = new List<object?> { "15/06/2023", "bad" };
        var german = new CultureInfo("de-DE");

        // Act (before 8.4.0 the unparsable elements became DateTime.MinValue)
        var results = WithCulture(new CultureInfo("en-US"), () => new[]
        {
            input.Parses<DateTime>("2025-01-01", "dd/MM/yyyy")?.ToList(),
            input.Parses<DateTime>("2025-01-01", new List<string?> { "dd/MM/yyyy" })?.ToList(),
            new ArrayList(input).Parses<DateTime>("2025-01-01", "dd/MM/yyyy")?.ToList(),
            new ArrayList(input).Parses<DateTime>("2025-01-01", new List<string?> { "dd/MM/yyyy" })?.ToList(),
            input.ParsesWith<DateTime>(german, "01.01.2025", "dd/MM/yyyy")?.ToList(),
            input.ParsesWith<DateTime>(german, "01.01.2025", new List<string?> { "dd/MM/yyyy" })?.ToList(),
            new ArrayList(input).ParsesWith<DateTime>(german, "01.01.2025", "dd/MM/yyyy")?.ToList(),
            new ArrayList(input).ParsesWith<DateTime>(german, "01.01.2025", new List<string?> { "dd/MM/yyyy" })?.ToList()
        });

        // Assert
        Assert.All(results, static result => Assert.Equal([new DateTime(2023, 6, 15), new DateTime(2025, 1, 1)], result));
    }

    [Fact]
    public void ParsesWith_NullProvider_IsInvariantOnEveryThread_Collection()
    {
        // Arrange
        var input = new List<object?> { "1.5" };

        // Act (created under the invariant culture, enumerated under de-DE)
        var (withNull, withCurrent) = WithCulture(CultureInfo.InvariantCulture, () => (input.ParsesWith<double>(null, 0d), input.ParsesWith<double>(CultureInfo.CurrentCulture, 0d)));
        var (enumeratedNull, enumeratedCurrent) = WithCulture(new CultureInfo("de-DE"), () => (withNull?.ToList(), withCurrent?.ToList()));

        // Assert (a null provider behaves like Parses, invariant since 9.0, where 8.x read de-DE: 15; an explicit provider is fixed when ParsesWith is called)
        Assert.Equal([1.5], enumeratedNull);
        Assert.Equal([1.5], enumeratedCurrent);
    }

    [Fact]
    public void ParsesWith_NullOrEmptyInput_ReturnsNull_Collection()
    {
        // Act & Assert
        Assert.Null(((List<object?>?)null).ParsesWith<int>(CultureInfo.InvariantCulture, 0));
        Assert.Null(new List<object?>().ParsesWith<int>(CultureInfo.InvariantCulture, 0));
        Assert.Null(((ArrayList?)null).ParsesWith<int>(CultureInfo.InvariantCulture, 0));
        Assert.Null(new ArrayList().ParsesWith<int>(CultureInfo.InvariantCulture, 0));
    }

    [Fact]
    public void ParsesWith_ProviderThrows_UsesDefaultValue_Collection()
    {
        // Arrange
        var input = new List<object?> { "5", "1.5", 7 };

        // Act
        var result = input.ParsesWith<int>(new ThrowingFormatProvider(), -1)?.ToList();

        // Assert (never throws; a boxed int does not need the provider)
        Assert.Equal([-1, -1, 7], result);
    }

    #endregion

    #region Order

    // 8.3.3 switched to PLINQ without AsOrdered for 1,000+ items, so large results came back scrambled. Against that code this
    // regression test fails only statistically (PLINQ does not guarantee a different order), on the current code it is exact.
    [Fact]
    public void Parses_LargeCollection_PreservesInputOrder_Collection()
    {
        // Arrange
        var input = Enumerable.Range(0, 5_000).Select(static x => (object?)x.ToString(System.Globalization.CultureInfo.InvariantCulture)).ToList();

        // Act
        var result = input.Parses<int>(0)?.ToList();

        // Assert
        Assert.Equal(Enumerable.Range(0, 5_000), result);
    }

    #endregion

    /// <summary>A read-only <see cref="IDictionary{TKey, TValue}"/> that enumerates the given entries as they are, a <c>null</c> key included.</summary>
    private sealed class EntriesDictionary(params KeyValuePair<object, object?>[] entries) : IDictionary<object, object?>
    {
        public ICollection<object> Keys => [.. entries.Select(static x => x.Key)];

        public ICollection<object?> Values => [.. entries.Select(static x => x.Value)];

        public int Count => entries.Length;

        public bool IsReadOnly => true;

        public object? this[object key]
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public void Add(object key, object? value) => throw new NotSupportedException();

        public void Add(KeyValuePair<object, object?> item) => throw new NotSupportedException();

        public void Clear() => throw new NotSupportedException();

        public bool Contains(KeyValuePair<object, object?> item) => entries.Contains(item);

        public bool ContainsKey(object key) => entries.Any(x => Equals(x.Key, key));

        public void CopyTo(KeyValuePair<object, object?>[] array, int arrayIndex) => entries.CopyTo(array, arrayIndex);

        public IEnumerator<KeyValuePair<object, object?>> GetEnumerator() => ((IEnumerable<KeyValuePair<object, object?>>)entries).GetEnumerator();

        public bool Remove(object key) => throw new NotSupportedException();

        public bool Remove(KeyValuePair<object, object?> item) => throw new NotSupportedException();

        public bool TryGetValue(object key, out object? value) => throw new NotSupportedException();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
