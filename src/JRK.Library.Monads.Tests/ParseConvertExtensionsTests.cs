using System.Globalization;
using Xunit;

namespace JRK.Library.Monads.Tests;

/// <summary>
/// Verifies how conversion and parsing extensions represent success, absence, and failure.
/// </summary>
public sealed class ParseConvertExtensionsTests
{
    /// <summary>
    /// Verifies that a synchronous value mapper receives the source and produces a success.
    /// </summary>
    [Fact]
    public void ConvertToWrapsMappedValue()
    {
        var result = "four".ConvertTo<string, int>(source => source.Length);

        Assert.Equal(4, result.Match<int>(value => value, error => throw error));
    }

    /// <summary>
    /// Verifies that both synchronous overloads capture the original exception.
    /// </summary>
    [Fact]
    public void ConvertToCapturesMapperExceptions()
    {
        var error = new FormatException("Invalid input.");
        Func<string, int> valueMapper = _ => throw error;
        Func<string, Result<int, Exception>> resultMapper = _ => throw error;

        var valueResult = "invalid".ConvertTo<string, int>(valueMapper);
        var mappedResult = "invalid".ConvertTo<string, int>(resultMapper);

        Assert.Same(error, valueResult.Match<Exception>(_ => throw new InvalidOperationException("Expected error."), exception => exception));
        Assert.Same(error, mappedResult.Match<Exception>(_ => throw new InvalidOperationException("Expected error."), exception => exception));
    }

    /// <summary>
    /// Verifies that a synchronous result mapper can return either a success or an error.
    /// </summary>
    [Fact]
    public void ConvertToPreservesMappedResult()
    {
        var error = new FormatException("Invalid input.");
        Func<string, Result<int, Exception>> mapper = source =>
        {
            if (source.Length == 4)
                return source.Length;

            return error;
        };

        var success = "four".ConvertTo<string, int>(mapper);
        var failure = "invalid".ConvertTo<string, int>(mapper);

        Assert.Equal(4, success.Match<int>(value => value, exception => throw exception));
        Assert.Same(error, failure.Match<Exception>(_ => throw new InvalidOperationException("Expected error."), exception => exception));
    }

    /// <summary>
    /// Verifies that an asynchronous value mapper is awaited and its value becomes a success.
    /// </summary>
    [Fact]
    public async Task ConvertToAsyncWrapsMappedValue()
    {
        Func<string, Task<int>> mapper = async source =>
        {
            await Task.Yield();
            return source.Length;
        };

        var result = await "four".ConvertToAsync<string, int>(mapper);

        Assert.Equal(4, result.Match<int>(value => value, error => throw error));
    }

    /// <summary>
    /// Verifies that both asynchronous overloads capture the original exception from a faulted task.
    /// </summary>
    [Fact]
    public async Task ConvertToAsyncCapturesMapperExceptions()
    {
        var error = new FormatException("Invalid input.");

        var valueResult = await "invalid".ConvertToAsync<string, int>(_ => Task.FromException<int>(error));
        var mappedResult = await "invalid".ConvertToAsync<string, int>(_ => Task.FromException<Result<int, Exception>>(error));

        Assert.Same(error, valueResult.Match<Exception>(_ => throw new InvalidOperationException("Expected error."), exception => exception));
        Assert.Same(error, mappedResult.Match<Exception>(_ => throw new InvalidOperationException("Expected error."), exception => exception));
    }

    /// <summary>
    /// Verifies that an asynchronous result mapper can return either a success or an error.
    /// </summary>
    [Fact]
    public async Task ConvertToAsyncPreservesMappedResult()
    {
        var error = new FormatException("Invalid input.");
        Func<string, Task<Result<int, Exception>>> mapper = async source =>
        {
            await Task.Yield();

            if (source.Length == 4)
                return source.Length;

            return error;
        };

        var success = await "four".ConvertToAsync<string, int>(mapper);
        var failure = await "invalid".ConvertToAsync<string, int>(mapper);

        Assert.Equal(4, success.Match<int>(value => value, exception => throw exception));
        Assert.Same(error, failure.Match<Exception>(_ => throw new InvalidOperationException("Expected error."), exception => exception));
    }

    /// <summary>
    /// Verifies that an option mapper can return either a value or an empty option.
    /// </summary>
    [Fact]
    public void ConvertToOptionPreservesMappedOption()
    {
        Func<string, Option<int>> mapper = source =>
        {
            if (source.Length > 0)
                return Option.Some(source.Length);

            return Option.None;
        };

        var some = "four".ConvertToOption(mapper);
        var none = "".ConvertToOption(mapper);

        Assert.Equal<int?>(4, some.Match<int?>(value => value, () => null));
        Assert.Null(none.Match<int?>(value => value, () => null));
    }

    /// <summary>
    /// Verifies that an exception from an option mapper propagates to the caller.
    /// </summary>
    [Fact]
    public void ConvertToOptionPropagatesMapperException()
    {
        var error = new FormatException("Invalid input.");

        var thrown = Assert.Throws<FormatException>(() =>
        {
            _ = "invalid".ConvertToOption<string, int>(_ => throw error);
        });

        Assert.Same(error, thrown);
    }

    /// <summary>
    /// Verifies that parsing returns a value for valid input and an empty option for invalid input.
    /// </summary>
    /// <param name="source">The text to parse.</param>
    /// <param name="expected">The parsed value, or <see langword="null"/> if parsing should fail.</param>
    [Theory]
    [InlineData("42", 42)]
    [InlineData("invalid", null)]
    public void ParseReturnsValueOrNone(string source, int? expected)
    {
        var result = source.Parse<int>();

        Assert.Equal(expected, result.Match<int?>(value => value, () => null));
    }

    /// <summary>
    /// Verifies that parsing uses the supplied number format.
    /// </summary>
    [Fact]
    public void ParseUsesFormatProvider()
    {
        var provider = new NumberFormatInfo { NumberDecimalSeparator = ",", NumberGroupSeparator = "." };

        var result = "1,5".Parse<decimal>(provider);

        Assert.Equal(1.5m, result.Match<decimal>(value => value, () => throw new InvalidOperationException("Expected Some.")));
    }

    /// <summary>
    /// Verifies that successful parsing preserves the parsed value.
    /// </summary>
    [Fact]
    public void ParseToResultReturnsParsedValue()
    {
        var result = "42".ParseToResult<int>();

        Assert.Equal(42, result.Match<int>(value => value, error => throw error));
    }

    /// <summary>
    /// Verifies that invalid and out-of-range integers retain different parsing errors.
    /// </summary>
    /// <param name="source">The integer text that fails to parse.</param>
    /// <param name="expectedErrorType">The concrete exception type expected in the error case.</param>
    [Theory]
    [InlineData("invalid", typeof(FormatException))]
    [InlineData("2147483648", typeof(OverflowException))]
    public void ParseToResultCapturesParsingException(string source, Type expectedErrorType)
    {
        var result = source.ParseToResult<int>(CultureInfo.InvariantCulture);

        var error = result.Match<Exception>(_ => throw new InvalidOperationException("Expected a parsing error."), exception => exception);
        Assert.IsType(expectedErrorType, error);
    }

    /// <summary>
    /// Verifies that result-based parsing honors a supplied decimal separator.
    /// </summary>
    [Fact]
    public void ParseToResultUsesFormatProvider()
    {
        var provider = new NumberFormatInfo { NumberDecimalSeparator = ",", NumberGroupSeparator = "." };

        var result = "1,5".ParseToResult<decimal>(provider);

        Assert.Equal(1.5m, result.Match<decimal>(value => value, error => throw error));
    }
}
