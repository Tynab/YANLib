namespace YANLib.Tests.Library;

public partial class YANRandomTest
{
    #region NextInt32

    [Fact]
    public void NextInt32_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextInt32();

        // Assert
        Assert.True(result is > int.MinValue and < int.MaxValue);
    }

    [Fact]
    public void NextInt32_MultipleCallsReturnDifferentValues_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result1 = random.NextInt32();
        var result2 = random.NextInt32();
        var result3 = random.NextInt32();

        // Assert
        Assert.False(result1 == result2 && result2 == result3);
    }

    #endregion

    #region NextDecimal

    [Fact]
    public void NextDecimal_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextDecimal();

        // Assert
        Assert.True(result is > decimal.MinValue and < decimal.MaxValue);
    }

    [Fact]
    public void NextDecimal_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        decimal min = -100;
        decimal max = 100;

        // Act
        var result = random.NextDecimal(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextDecimal_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        decimal min = 100;
        decimal max = -100;

        // Act
        var result = random.NextDecimal(min, max);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void NextDecimal_NoParameters_IsUniformInUnitInterval_RandomExtension()
    {
        // Arrange
        var random = new Random(42);
        const int draws = 100_000;
        var upperFifth = 0;
        var belowOneTenth = 0;

        // Act
        for (var i = 0; i < draws; i++)
        {
            var value = random.NextDecimal();

            Assert.True(value is >= 0m and < 1m);

            if (value >= 0.8m)
            {
                upperFifth++;
            }

            if (value < 0.1m)
            {
                belowOneTenth++;
            }
        }

        // Assert
        Assert.InRange(upperFifth, draws * 18 / 100, draws * 22 / 100);
        Assert.InRange(belowOneTenth, draws * 8 / 100, draws * 12 / 100);
    }

    #endregion

    #region NextBool

    [Fact]
    public void NextBool_ReturnsBooleanValue_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextBool();

        // Assert
        _ = Assert.IsType<bool>(result);
    }

    [Fact]
    public void NextBool_MultipleCallsReturnMixOfValues_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var results = new List<bool>();

        // Act
        for (var i = 0; i < 100; i++)
        {
            results.Add(random.NextBool());
        }

        // Assert
        Assert.Contains(true, results);
        Assert.Contains(false, results);
    }

    #endregion

    #region NextByte

    [Fact]
    public void NextByte_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextByte();

        // Assert
        Assert.True(result is > byte.MinValue and < byte.MaxValue);
    }

    [Fact]
    public void NextByte_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        byte min = 10;
        byte max = 100;

        // Act
        var result = random.NextByte(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextByte_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        byte min = 100;
        byte max = 10;

        // Act
        var result = random.NextByte(min, max);

        // Assert
        Assert.Equal((byte)0, result);
    }

    #endregion

    #region NextSbyte

    [Fact]
    public void NextSbyte_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextSbyte();

        // Assert
        Assert.True(result is > sbyte.MinValue and < sbyte.MaxValue);
    }

    [Fact]
    public void NextSbyte_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        sbyte min = -50;
        sbyte max = 50;

        // Act
        var result = random.NextSbyte(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextSbyte_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        sbyte min = 50;
        sbyte max = -50;

        // Act
        var result = random.NextSbyte(min, max);

        // Assert
        Assert.Equal((sbyte)0, result);
    }

    #endregion

    #region NextShort

    [Fact]
    public void NextShort_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextShort();

        // Assert
        Assert.True(result is > short.MinValue and < short.MaxValue);
    }

    [Fact]
    public void NextShort_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        short min = -1000;
        short max = 1000;

        // Act
        var result = random.NextShort(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextShort_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        short min = 1000;
        short max = -1000;

        // Act
        var result = random.NextShort(min, max);

        // Assert
        Assert.Equal((short)0, result);
    }

    #endregion

    #region NextUshort

    [Fact]
    public void NextUshort_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextUshort();

        // Assert
        Assert.True(result is > ushort.MinValue and < ushort.MaxValue);
    }

    [Fact]
    public void NextUshort_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        ushort min = 1000;
        ushort max = 5000;

        // Act
        var result = random.NextUshort(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextUshort_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        ushort min = 5000;
        ushort max = 1000;

        // Act
        var result = random.NextUshort(min, max);

        // Assert
        Assert.Equal((ushort)0, result);
    }

    #endregion

    #region NextInt

    [Fact]
    public void NextInt_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextInt();

        // Assert
        Assert.True(result is > int.MinValue and < int.MaxValue);
    }

    [Fact]
    public void NextInt_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = -10000;
        var max = 10000;

        // Act
        var result = random.NextInt(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextInt_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = 10000;
        var max = -10000;

        // Act
        var result = random.NextInt(min, max);

        // Assert
        Assert.Equal(0, result);
    }

    #endregion

    #region NextUint

    [Fact]
    public void NextUint_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextUint();

        // Assert
        Assert.True(result is > uint.MinValue and < uint.MaxValue);
    }

    [Fact]
    public void NextUint_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        uint min = 10000;
        uint max = 50000;

        // Act
        var result = random.NextUint(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextUint_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        uint min = 50000;
        uint max = 10000;

        // Act
        var result = random.NextUint(min, max);

        // Assert
        Assert.Equal(0u, result);
    }

    #endregion

    #region NextLong

    [Fact]
    public void NextLong_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextLong();

        // Assert
        Assert.True(result is > long.MinValue and < long.MaxValue);
    }

    [Fact]
    public void NextLong_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        long min = -1000000;
        long max = 1000000;

        // Act
        var result = random.NextLong(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextLong_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        long min = 1000000;
        long max = -1000000;

        // Act
        var result = random.NextLong(min, max);

        // Assert
        Assert.Equal(0L, result);
    }

    #endregion

    #region NextUlong

    [Fact]
    public void NextUlong_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextUlong();

        // Assert
        Assert.True(result is > ulong.MinValue and < ulong.MaxValue);
    }

    [Fact]
    public void NextUlong_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        ulong min = 1000000;
        ulong max = 5000000;

        // Act
        var result = random.NextUlong(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextUlong_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        ulong min = 5000000;
        ulong max = 1000000;

        // Act
        var result = random.NextUlong(min, max);

        // Assert
        Assert.Equal(0UL, result);
    }

    #endregion

    #region NextNint

    [Fact]
    public void NextNint_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextNint();

        // Assert
        Assert.True(result >= nint.MinValue && result <= nint.MaxValue);
    }

    [Fact]
    public void NextNint_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        nint min = -10000;
        nint max = 10000;

        // Act
        var result = random.NextNint(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextNint_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        nint min = 10000;
        nint max = -10000;

        // Act
        var result = random.NextNint(min, max);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void NextNint_NoParameters_CoversNegativeAndPositiveValues_RandomExtension()
    {
        // Arrange (fixed seed: deterministic; 8.3.3 crashed the process here with a stack overflow)
        var random = new Random(20251113);

        // Act
        var results = Enumerable.Range(0, 10_000).Select(_ => random.NextNint()).ToList();

        // Assert (each half of the range is expected about 5,000 times)
        Assert.True(results.Count(static x => x < 0) > 4_000);
        Assert.True(results.Count(static x => x > 0) > 4_000);
    }

    #endregion

    #region NextNuint

    [Fact]
    public void NextNuint_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextNuint();

        // Assert
        Assert.True(result >= nuint.MinValue && result <= nuint.MaxValue);
    }

    [Fact]
    public void NextNuint_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        nuint min = 10000;
        nuint max = 50000;

        // Act
        var result = random.NextNuint(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextNuint_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        nuint min = 50000;
        nuint max = 10000;

        // Act
        var result = random.NextNuint(min, max);

        // Assert
        Assert.Equal((nuint)0, result);
    }

    [Fact]
    public void NextNuint_NoParameters_CoversWholeRange_RandomExtension()
    {
        // Arrange (fixed seed: deterministic)
        var random = new Random(20251113);
        var upperHalf = nuint.MaxValue / 2;

        // Act
        var results = Enumerable.Range(0, 10_000).Select(_ => random.NextNuint()).ToList();

        // Assert (8.3.3 returned 0 for about half of the calls and never a value in the upper half)
        Assert.True(results.Count(x => x > upperHalf) > 4_000);
        Assert.True(results.Count(static x => x == 0) < 10);
    }

    [Fact]
    public void NextNuint_WithMinMax_CoversWholeInterval_RandomExtension()
    {
        // Arrange (fixed seed: deterministic)
        var random = new Random(20251113);
        nuint min = 10;
        nuint max = 20;

        // Act
        var results = Enumerable.Range(0, 1_000).Select(_ => random.NextNuint(min, max)).ToHashSet();

        // Assert (max is exclusive, as for the other NextXxx methods)
        Assert.Equal(Enumerable.Range(10, 10).Select(static x => (nuint)x).ToHashSet(), results);
    }

    #endregion

    #region NextSingle

    [Fact]
    public void NextSingle_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextSingle();

        // Assert
        Assert.True(result is >= (float.MinValue / 100) and <= (float.MaxValue / 100));
    }

    [Fact]
    public void NextSingle_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = -100.5f;
        var max = 100.5f;

        // Act
        var result = random.NextSingle(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextSingle_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = 100.5f;
        var max = -100.5f;

        // Act
        var result = random.NextSingle(min, max);

        // Assert
        Assert.Equal(0f, result);
    }

    #endregion

    #region NextDouble

    [Fact]
    public void NextDouble_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextDouble();

        // Assert
        Assert.True(result is >= 0 and < 1);
    }

    [Fact]
    public void NextDouble_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = -100.5;
        var max = 100.5;

        // Act
        var result = random.NextDouble(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextDouble_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = 100.5;
        var max = -100.5;

        // Act
        var result = random.NextDouble(min, max);

        // Assert
        Assert.Equal(0.0, result);
    }

    #endregion

    #region NextDateTime

    [Fact]
    public void NextDateTime_NoParameters_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextDateTime();

        // Assert
        Assert.True(result >= DateTime.MinValue && result <= DateTime.MaxValue);
    }

    [Fact]
    public void NextDateTime_WithMinMax_ReturnsValueInRange_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = new DateTime(2000, 1, 1);
        var max = new DateTime(2023, 12, 31);

        // Act
        var result = random.NextDateTime(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void NextDateTime_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var min = new DateTime(2023, 12, 31);
        var max = new DateTime(2000, 1, 1);

        // Act
        var result = random.NextDateTime(min, max);

        // Assert
        Assert.Equal(default, result);
    }

    #endregion

    #region NextChar

    [Fact]
    public void NextChar_ReturnsLowercaseLetter_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextChar();

        // Assert
        Assert.True(char.IsLower(result) && char.IsLetter(result));
    }

    [Fact]
    public void NextChar_MultipleCallsReturnDifferentValues_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var results = new HashSet<char>();

        // Act
        for (var i = 0; i < 20; i++)
        {
            _ = results.Add(random.NextChar());
        }

        // Assert
        Assert.True(results.Count > 1);
    }

    [Fact]
    public void NextChar_Range_ReturnsEveryCharacterOfTheHalfOpenRange_RandomExtension()
    {
        // Arrange
        var random = new Random(20261124);
        var results = new HashSet<char>();

        // Act
        for (var i = 0; i < 1_000; i++)
        {
            _ = results.Add(random.NextChar('a', 'f'));
        }

        // Assert
        Assert.Equal(['a', 'b', 'c', 'd', 'e'], results.Order());
    }

    [Fact]
    public void NextChar_RangeAtCharMaxValue_ExcludesMax_RandomExtension()
    {
        // Arrange
        var random = new Random(42);
        var min = (char)(char.MaxValue - 2);
        var results = new HashSet<char>();

        // Act
        for (var i = 0; i < 1_000; i++)
        {
            _ = results.Add(random.NextChar(min, char.MaxValue));
        }

        // Assert
        Assert.Equal([min, (char)(char.MaxValue - 1)], results.Order());
    }

    [Fact]
    public void NextChar_Range_Seeded_DrawsLikeNext_RandomExtension()
    {
        // Arrange
        var random = new Random(7);
        var reference = new Random(7);

        // Act & Assert
        for (var i = 0; i < 100; i++)
        {
            Assert.Equal((char)reference.Next('0', 'z'), random.NextChar('0', 'z'));
        }
    }

    [Fact]
    public void NextChar_MinEqualsMax_ReturnsMin_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextChar('q', 'q');

        // Assert
        Assert.Equal('q', result);
    }

    [Fact]
    public void NextChar_MinGreaterThanMax_ReturnsDefault_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextChar('z', 'a');

        // Assert
        Assert.Equal(default, result);
    }

    #endregion

    #region NextString

    [Fact]
    public void NextString_NoParameters_ReturnsRandomString_RandomExtension()
    {
        // Arrange
        var random = new Random();

        // Act
        var result = random.NextString();

        // Assert
        _ = Assert.IsType<string>(result);
        Assert.True(result.All(static c => char.IsLower(c) && char.IsLetter(c)));
    }

    [Fact]
    public void NextString_WithSize_ReturnsStringOfSpecifiedLength_RandomExtension()
    {
        // Arrange
        var random = new Random();
        var size = 10;

        // Act
        var result = random.NextString(size);

        // Assert
        Assert.Equal(size, result.Length);
        Assert.True(result.All(static c => char.IsLower(c) && char.IsLetter(c)));
    }

    [Fact]
    public void NextString_PassedInstance_DrawsTheLengthAndEveryCharacter_RandomExtension()
    {
        // 9.0.0: the length (when size is null) and every character are drawn from the passed instance, in order; 8.x drew the
        // characters from Random.Shared
        // Arrange
        var sized = new CountingRandom();
        var unsized = new CountingRandom();

        // Act
        var fixedLength = sized.NextString(8);
        var randomLength = unsized.NextString();

        // Assert
        Assert.Equal(8, fixedLength.Length);
        Assert.Equal(8, sized.Draws);
        Assert.Equal("zzzzzzzz", fixedLength);
        Assert.Equal(1 + randomLength.Length, unsized.Draws);
        Assert.True(randomLength.All(static c => c is >= 'a' and <= 'z'));
    }

    [Fact]
    public void NextString_SeededInstance_IsReproducible_RandomExtension()
    {
        // Act
        var first = new Random(42).NextString(16);
        var second = new Random(42).NextString(16);
        var firstUnsized = new Random(7).NextString();
        var secondUnsized = new Random(7).NextString();

        // Assert
        Assert.Equal(first, second);
        Assert.Equal(firstUnsized, secondUnsized);
    }

    /// <summary>A <see cref="Random"/> that counts its draws; each draw is the largest value below the exclusive upper bound.</summary>
    private sealed class CountingRandom : Random
    {
        public int Draws { get; private set; }

        public override int Next() => Count(int.MaxValue - 1);

        public override int Next(int maxValue) => Count(Math.Max(0, maxValue - 1));

        public override int Next(int minValue, int maxValue) => Count(Math.Max(minValue, maxValue - 1));

        public override long NextInt64() => Count(long.MaxValue - 1);

        public override long NextInt64(long maxValue) => Count(Math.Max(0, maxValue - 1));

        public override long NextInt64(long minValue, long maxValue) => Count(Math.Max(minValue, maxValue - 1));

        public override double NextDouble() => Count(Math.BitDecrement(1.0));

        public override float NextSingle() => Count(MathF.BitDecrement(1f));

        public override void NextBytes(byte[] buffer) => Draws++;

        public override void NextBytes(Span<byte> buffer) => Draws++;

        protected override double Sample() => Count(Math.BitDecrement(1.0));

        private T Count<T>(T value)
        {
            Draws++;

            return value;
        }
    }

    #endregion

    #region GenerateRandom

    [Fact]
    public void GenerateRandom_Int_ReturnsRandomInt_RandomGeneric()
    {
        // Act
        var result = YANRandom.GenerateRandom<int>();

        // Assert
        _ = Assert.IsType<int>(result);
    }

    [Fact]
    public void GenerateRandom_Double_WithMinMax_ReturnsValueInRange_RandomGeneric()
    {
        // Arrange
        var min = -100.5;
        var max = 100.5;

        // Act
        var result = YANRandom.GenerateRandom<double>(min, max);

        // Assert
        Assert.True(result >= min && result <= max);
    }

    [Fact]
    public void GenerateRandom_DateTime_ReturnsRandomDateTime_RandomGeneric()
    {
        // Act
        var result = YANRandom.GenerateRandom<DateTime>();

        // Assert
        _ = Assert.IsType<DateTime>(result);
        Assert.True(result >= DateTime.MinValue && result <= DateTime.MaxValue);
    }

    [Fact]
    public void GenerateRandom_String_ReturnsRandomString_RandomGeneric()
    {
        // Act
        var result = YANRandom.GenerateRandom<string>();

        // Assert
        _ = Assert.IsType<string>(result);
        Assert.NotNull(result);
        Assert.True(result.All(static c => char.IsLower(c) && char.IsLetter(c)));
    }

    [Fact]
    public void GenerateRandom_Bool_ReturnsRandomBool_RandomGeneric()
    {
        // Act
        var result = YANRandom.GenerateRandom<bool>();

        // Assert
        _ = Assert.IsType<bool>(result);
    }

    [Fact]
    public void GenerateRandom_NullCollection_ReturnsDefault_RandomCollection()
    {
        // Arrange
        IEnumerable<int>? collection = null;

        // Act
        var result = collection.GenerateRandom();

        // Assert
        Assert.Equal(default, result);
    }

    [Fact]
    public void GenerateRandom_EmptyCollection_ReturnsDefault_RandomCollection()
    {
        // Arrange
        var collection = Array.Empty<int>();

        // Act
        var result = collection.GenerateRandom();

        // Assert
        Assert.Equal(default, result);
    }

    [Fact]
    public void GenerateRandom_SingleItemCollection_ReturnsThatItem_RandomCollection()
    {
        // Arrange
        var collection = new[] { 42 };

        // Act
        var result = collection.GenerateRandom();

        // Assert
        Assert.Equal(42, result);
    }

    [Fact]
    public void GenerateRandom_MultipleItemCollection_ReturnsItemFromCollection_RandomCollection()
    {
        // Arrange
        var collection = new[] { 1, 2, 3, 4, 5 };

        // Act
        var result = collection.GenerateRandom();

        // Assert
        Assert.Contains(result, collection);
    }

    [Fact]
    public void GenerateRandom_ListCollection_ReturnsItemFromCollection_RandomCollection()
    {
        // Arrange
        var collection = new List<int> { 10, 20, 30, 40, 50 };

        // Act
        var result = collection.GenerateRandom();

        // Assert
        Assert.Contains(result, collection);
    }

    [Fact]
    public void GenerateRandom_FloatCollection_ReturnsItemFromCollection_RandomCollection()
    {
        // Arrange
        var collection = new[] { 1.1f, 2.2f, 3.3f, 4.4f, 5.5f };

        // Act
        var result = collection.GenerateRandom();

        // Assert
        Assert.Contains(result, collection);
    }

    [Fact]
    public void GenerateRandom_DateTimeCollection_ReturnsItemFromCollection_RandomCollection()
    {
        // Arrange
        var collection = new[]
        {
            new DateTime(2020, 1, 1),
            new DateTime(2021, 1, 1),
            new DateTime(2022, 1, 1),
            new DateTime(2023, 1, 1)
        };

        // Act
        var result = collection.GenerateRandom();

        // Assert
        Assert.Contains(result, collection);
    }

    [Fact]
    public void GenerateRandom_NullParams_ReturnsDefault_RandomParams()
    {
        // Arrange
        int[]? parameters = null;

        // Act
        var result = YANRandom.GenerateRandom(parameters);

        // Assert
        Assert.Equal(default, result);
    }

    [Fact]
    public void GenerateRandom_EmptyParams_ReturnsDefault_RandomParams()
    {
        // Act
        var result = YANRandom.GenerateRandom(Array.Empty<int>());

        // Assert
        Assert.Equal(default, result);
    }

    [Fact]
    public void GenerateRandom_SingleItemParams_ReturnsThatItem_RandomParams()
    {
        // Act
        var result = YANRandom.GenerateRandom(42);

        // Assert
        Assert.Equal(42, result);
    }

    [Fact]
    public void GenerateRandom_MultipleItemParams_ReturnsItemFromParams_RandomParams()
    {
        // Arrange
        var parameters = new[] { 1, 2, 3, 4, 5 };

        // Act
        var result = YANRandom.GenerateRandom(1, 2, 3, 4, 5);

        // Assert
        Assert.Contains(result, parameters);
    }

    [Fact]
    public void GenerateRandom_FloatParams_ReturnsItemFromParams_RandomParams()
    {
        // Arrange
        var parameters = new[] { 1.1f, 2.2f, 3.3f, 4.4f, 5.5f };

        // Act
        var result = YANRandom.GenerateRandom(1.1f, 2.2f, 3.3f, 4.4f, 5.5f);

        // Assert
        Assert.Contains(result, parameters);
    }

    [Fact]
    public void GenerateRandom_DateTimeParams_ReturnsItemFromParams_RandomParams()
    {
        // Arrange
        var date1 = new DateTime(2020, 1, 1);
        var date2 = new DateTime(2021, 1, 1);
        var date3 = new DateTime(2022, 1, 1);
        var date4 = new DateTime(2023, 1, 1);

        var parameters = new[] { date1, date2, date3, date4 };

        // Act
        var result = YANRandom.GenerateRandom(date1, date2, date3, date4);

        // Assert
        Assert.Contains(result, parameters);
    }

    [Fact]
    public void GenerateRandom_MultipleCallsReturnDifferentValues_RandomParams()
    {
        // Arrange
        var parameters = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        var results = new HashSet<int>();

        // Act
        for (var i = 0; i < 50; i++)
        {
            _ = results.Add(YANRandom.GenerateRandom(parameters));
        }

        // Assert
        Assert.True(results.Count >= 3);
    }

    #endregion

    #region GenerateRandom with typed bounds

    [Fact]
    public void GenerateRandom_TypedIntBounds_ReturnsValuesInRange_RandomGeneric()
    {
        // Arrange
        var results = new HashSet<int>();

        // Act
        for (var i = 0; i < 2_000; i++)
        {
            var result = YANRandom.GenerateRandom<int>(1, 100);

            Assert.InRange(result, 1, 99);
            _ = results.Add(result);
        }

        // Assert
        Assert.True(results.Count > 50);
    }

    [Fact]
    public void GenerateRandom_TypedDoubleBounds_ReturnsValuesInRange_RandomGeneric()
    {
        // Arrange
        var results = new HashSet<double>();

        // Act
        for (var i = 0; i < 100; i++)
        {
            var result = YANRandom.GenerateRandom(-10.5, 10.5);

            Assert.True(result is >= -10.5 and < 10.5);
            _ = results.Add(result);
        }

        // Assert
        Assert.True(results.Count > 2);
    }

    [Fact]
    public void GenerateRandom_TypedDateTimeBounds_ReturnsValueInRangeWithKindOfMin_RandomGeneric()
    {
        // Arrange
        var min = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var max = new DateTime(2020, 1, 2, 0, 0, 0, DateTimeKind.Utc);
        var results = new HashSet<DateTime>();

        // Act
        for (var i = 0; i < 200; i++)
        {
            var result = YANRandom.GenerateRandom(min, max);

            Assert.True(result >= min && result < max);
            Assert.Equal(DateTimeKind.Utc, result.Kind);
            _ = results.Add(result);
        }

        // Assert
        Assert.True(results.Count > 2);
    }

    [Fact]
    public void GenerateRandom_TypedCharBounds_ReturnsCharsInRange_RandomGeneric()
    {
        // Arrange
        var results = new HashSet<char>();

        // Act
        for (var i = 0; i < 200; i++)
        {
            _ = results.Add(YANRandom.GenerateRandom('a', 'c'));
        }

        // Assert
        Assert.Equal(['a', 'b'], results.Order());
    }

    [Fact]
    public void GenerateRandom_TypedBoundsMinGreaterThanMax_ReturnsDefault_RandomGeneric()
    {
        // Act
        var result = YANRandom.GenerateRandom(5, 1);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void GenerateRandom_TypedBoolPair_ReturnsEitherValue_RandomGeneric()
    {
        // pin: a type without a range still picks one of the two values
        // Arrange
        var results = new HashSet<bool>();

        // Act
        for (var i = 0; i < 200; i++)
        {
            _ = results.Add(YANRandom.GenerateRandom(true, false));
        }

        // Assert
        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void GenerateRandom_NamedGuidBounds_ReturnsOneOfThem_RandomGeneric()
    {
        // compiled against 8.3.3, both two-bound calls bound to GenerateRandom<T>(object?, object?) and returned Guid.Empty; pin: a call with
        // one named bound still binds there
        // Arrange
        var first = new Guid("11111111-1111-1111-1111-111111111111");
        var second = new Guid("22222222-2222-2222-2222-222222222222");
        Guid[] bounds = [first, second];

        // Act & Assert
        for (var i = 0; i < 50; i++)
        {
            Assert.Contains(YANRandom.GenerateRandom<Guid>(min: first, max: second), bounds);
            Assert.Contains(YANRandom.GenerateRandom<Guid>(first, max: second), bounds);
        }

        Assert.Equal(Guid.Empty, YANRandom.GenerateRandom<Guid>(max: second));
    }

    [Fact]
    public void GenerateRandom_TwoValuesAsArray_ReturnsOneOfThem_RandomParams()
    {
        // pin: an explicit array still binds to params T[] after GenerateRandom<T>(T min, T max) was added
        // Act & Assert
        for (var i = 0; i < 200; i++)
        {
            Assert.Contains(YANRandom.GenerateRandom(new[] { 1, 100 }), new[] { 1, 100 });
        }
    }

    #endregion

    #region Half-open ranges

    [Fact]
    public void NextUlong_AdjacentBounds_ReturnsMin_RandomExtension()
    {
        // Arrange
        var random = new Random(1);

        // Act & Assert
        for (var i = 0; i < 1_000; i++)
        {
            Assert.Equal(5UL, random.NextUlong(5UL, 6UL));
        }
    }

    [Fact]
    public void NextUlong_EqualBounds_ReturnsMin_RandomExtension()
    {
        // pin: equal bounds return min, as before the half-open fix
        // Act
        var result = new Random(1).NextUlong(7UL, 7UL);

        // Assert
        Assert.Equal(7UL, result);
    }

    [Fact]
    public void NextDateTime_AdjacentTicks_ReturnsMin_RandomExtension()
    {
        // Arrange
        var random = new Random(1);
        var min = new DateTime(2024, 1, 1, 0, 0, 0, 500, DateTimeKind.Utc);
        var max = min.AddTicks(1);

        // Act & Assert
        for (var i = 0; i < 1_000; i++)
        {
            Assert.Equal(min, random.NextDateTime(min, max));
        }
    }

    [Fact]
    public void NextDateTime_WithMinMax_KeepsSubSecondTicksAndKind_RandomExtension()
    {
        // pin: already correct before area C (ticks, and the parse fast path keeps Kind); guards the tick-based range
        // Arrange
        var random = new Random(1);
        var min = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var max = min.AddSeconds(1);
        var subSecond = false;

        // Act
        for (var i = 0; i < 100; i++)
        {
            var result = random.NextDateTime(min, max);

            // Assert
            Assert.Equal(DateTimeKind.Utc, result.Kind);
            Assert.True(result >= min && result < max);
            subSecond |= result.Ticks % TimeSpan.TicksPerSecond != 0;
        }

        Assert.True(subSecond);
    }

    [Fact]
    public void NextSingle_DrawJustBelowOne_StaysBelowMax_RandomExtension()
    {
        // Act
        var result = new UpperEdgeRandom().NextSingle(1f, 2f);

        // Assert
        Assert.Equal(MathF.BitDecrement(2f), result);
    }

    [Fact]
    public void NextDouble_DrawJustBelowOne_StaysBelowMax_RandomExtension()
    {
        // Act
        var result = new UpperEdgeRandom().NextDouble(1.0, 2.0);

        // Assert
        Assert.Equal(Math.BitDecrement(2.0), result);
    }

    [Fact]
    public void NextDecimal_DrawJustBelowOne_StaysBelowMax_RandomExtension()
    {
        // Arrange
        var min = 10_000_000_000_000_000_000_000_000_000m;
        var max = min + 1;

        // Act
        var result = new UpperEdgeRandom().NextDecimal(min, max);

        // Assert
        Assert.True(result >= min && result < max);
    }

    [Fact]
    public void NextDecimal_RoundingToMax_StaysBelowMax_RandomExtension()
    {
        // Arrange
        var random = new Random(1);
        var min = 10_000_000_000_000_000_000_000_000_000m;
        var max = min + 1;

        // Act & Assert
        for (var i = 0; i < 1_000; i++)
        {
            Assert.Equal(min, random.NextDecimal(min, max));
        }
    }

    [Fact]
    public void NextDouble_FullRange_ReturnsFiniteValues_RandomExtension()
    {
        // Arrange
        var random = new Random(1);

        // Act & Assert
        for (var i = 0; i < 1_000; i++)
        {
            Assert.True(double.IsFinite(random.NextDouble(double.MinValue, double.MaxValue)));
        }
    }

    [Fact]
    public void NextDecimal_FullRange_DoesNotThrow_RandomExtension()
    {
        // Arrange
        var random = new Random(1);
        var negative = false;
        var positive = false;

        // Act
        for (var i = 0; i < 1_000; i++)
        {
            var result = random.NextDecimal(decimal.MinValue, decimal.MaxValue);

            negative |= result < 0;
            positive |= result > 0;
        }

        // Assert
        Assert.True(negative && positive);
    }

    [Fact]
    public void NextBoundedFloatingPoint_EqualBounds_ReturnBound_RandomExtension()
    {
        // pin: equal bounds return the bound, as before the half-open clamp
        // Arrange
        var random = new Random(1);
        var date = new DateTime(2024, 1, 1, 0, 0, 0, 123, DateTimeKind.Local);

        // Act & Assert
        Assert.Equal(1.5, random.NextDouble(1.5, 1.5));
        Assert.Equal(1.5f, random.NextSingle(1.5f, 1.5f));
        Assert.Equal(2m, random.NextDecimal(2m, 2m));
        Assert.Equal(date, random.NextDateTime(date, date));
    }

    [Fact]
    public void GenerateRandom_CharObjectBounds_HonoursRange_RandomGeneric()
    {
        // Arrange
        var results = new HashSet<char>();

        // Act
        for (var i = 0; i < 200; i++)
        {
            _ = results.Add(YANRandom.GenerateRandom<char>((object)'a', (object)'c'));
        }

        // Assert
        Assert.Equal(['a', 'b'], results.Order());
    }

    [Fact]
    public void GenerateRandom_CharWithoutBounds_ReturnsLowercaseLetter_RandomGeneric()
    {
        // Act
        var result = YANRandom.GenerateRandom<char>(null, null);

        // Assert
        Assert.InRange(result, 'a', 'z');
    }

    [Fact]
    public void NextBoolAndNextChar_Seeded_KeepTheirSequences_RandomExtension()
    {
        // pin: the direct NextBool and NextChar keep the seeded sequences of the boxing versions
        // Arrange
        var random = new Random(7);
        var reference = new Random(7);
        const string letters = "abcdefghijklmnopqrstuvwxyz";

        // Act & Assert
        for (var i = 0; i < 100; i++)
        {
            Assert.Equal(reference.Next(0, 2) == 1, random.NextBool());
            Assert.Equal(letters[reference.Next(0, letters.Length)], random.NextChar());
        }
    }

    /// <summary>A <see cref="Random"/> whose draws are the largest values below the exclusive upper bounds, and whose random bytes are all 0xFF.</summary>
    private sealed class UpperEdgeRandom : Random
    {
        public override void NextBytes(byte[] buffer) => Array.Fill(buffer, byte.MaxValue);

        public override void NextBytes(Span<byte> buffer) => buffer.Fill(byte.MaxValue);

        public override double NextDouble() => Math.BitDecrement(1.0);

        public override float NextSingle() => MathF.BitDecrement(1f);

        public override long NextInt64(long maxValue) => maxValue - 1;

        public override long NextInt64(long minValue, long maxValue) => minValue == maxValue ? minValue : maxValue - 1;
    }

    #endregion
}
