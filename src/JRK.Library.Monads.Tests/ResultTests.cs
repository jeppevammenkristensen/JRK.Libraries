using Xunit;

namespace JRK.Library.Monads.Tests;

/// <summary>
/// Verifies the case indicators and synchronous operations of the result union.
/// </summary>
public sealed class ResultTests
{
    /// <summary>
    /// Verifies that a success value sets only the success indicator.
    /// </summary>
    [Fact]
    public void SuccessSetsOnlyIsOK()
    {
        Result<int, string> result = 42;

        Assert.True(result.IsOK);
        Assert.False(result.IsError);
    }

    /// <summary>
    /// Verifies that an error value sets only the error indicator.
    /// </summary>
    [Fact]
    public void ErrorSetsOnlyIsError()
    {
        Result<int, string> result = "failure";

        Assert.False(result.IsOK);
        Assert.True(result.IsError);
    }

    /// <summary>
    /// Verifies that mapping a success transforms its value and can change its type.
    /// </summary>
    [Fact]
    public void MapTransformsSuccess()
    {
        Result<int, string> result = 21;

        var mapped = result.Map(value => value * 2L);

        Assert.Equal(42L, mapped is long actual ? actual : throw new InvalidOperationException("Expected success."));
    }

    /// <summary>
    /// Verifies that mapping an error preserves the error without invoking the mapper.
    /// </summary>
    [Fact]
    public void MapPreservesErrorWithoutCallingMapper()
    {
        Result<int, string> result = "failure";

        var mapped = result.Map<long>(_ => throw new InvalidOperationException("Unexpected success mapper."));

        Assert.Equal("failure", mapped is string actual ? actual : throw new InvalidOperationException("Expected error."));
    }

    /// <summary>
    /// Verifies that binding a success passes its value to the binder and returns the next success.
    /// </summary>
    [Fact]
    public void BindReturnsNextSuccess()
    {
        Result<int, string> result = 21;

        var bound = result.Bind<long>(value => value * 2L);

        Assert.Equal(42L, bound is long actual ? actual : throw new InvalidOperationException("Expected success."));
    }

    /// <summary>
    /// Verifies that a binder can turn a success into an error.
    /// </summary>
    [Fact]
    public void BindCanReturnAnError()
    {
        Result<int, string> result = 42;

        var bound = result.Bind<long>(value => $"rejected {value}");

        Assert.Equal("rejected 42", bound is string actual ? actual : throw new InvalidOperationException("Expected error."));
    }

    /// <summary>
    /// Verifies that binding an error preserves the error without invoking the binder.
    /// </summary>
    [Fact]
    public void BindPreservesErrorWithoutCallingBinder()
    {
        Result<int, string> result = "failure";

        var bound = result.Bind<long>(_ => throw new InvalidOperationException("Unexpected binder."));

        Assert.Equal("failure", bound is string actual ? actual : throw new InvalidOperationException("Expected error."));
    }

    /// <summary>
    /// Verifies that mapping an error transforms its value and can change its type.
    /// </summary>
    [Fact]
    public void MapErrorTransformsError()
    {
        Result<int, string> result = "failure";

        var mapped = result.MapError(error => (long)error.Length);

        Assert.Equal(7L, mapped is long actual ? actual : throw new InvalidOperationException("Expected error."));
    }

    /// <summary>
    /// Verifies that mapping the error of a success preserves the value without invoking the error mapper.
    /// </summary>
    [Fact]
    public void MapErrorPreservesSuccessWithoutCallingMapper()
    {
        Result<int, string> result = 42;

        var mapped = result.MapError<long>(_ => throw new InvalidOperationException("Unexpected error mapper."));

        Assert.Equal(42, mapped is int actual ? actual : throw new InvalidOperationException("Expected success."));
    }

    /// <summary>
    /// Verifies that matching a success passes its value to only the success handler.
    /// </summary>
    [Fact]
    public void MatchSelectsSuccessHandler()
    {
        Result<int, string> result = 42;

        var matched = result.Match(value => $"success: {value}",
            _ => throw new InvalidOperationException("Unexpected error handler."));

        Assert.Equal("success: 42", matched);
    }

    /// <summary>
    /// Verifies that matching an error passes its value to only the error handler.
    /// </summary>
    [Fact]
    public void MatchSelectsErrorHandler()
    {
        Result<int, string> result = "failure";

        var matched = result.Match(_ => throw new InvalidOperationException("Unexpected success handler."),
            error => $"error: {error}");

        Assert.Equal("error: failure", matched);
    }

    /// <summary>
    /// Verifies that a success value is returned without invoking the fallback.
    /// </summary>
    [Fact]
    public void GetOrElseReturnsSuccessWithoutCallingFallback()
    {
        Result<int, string> result = 42;

        var value = result.GetOrElse(_ => throw new InvalidOperationException("Unexpected fallback."));

        Assert.Equal(42, value);
    }

    /// <summary>
    /// Verifies that the fallback receives the error and supplies the returned value.
    /// </summary>
    [Fact]
    public void GetOrElseComputesFallbackFromError()
    {
        Result<int, string> result = "failure";

        var value = result.GetOrElse(error => error.Length);

        Assert.Equal(7, value);
    }

    /// <summary>
    /// Verifies that conversion to an option preserves a success, even when it is the default value.
    /// </summary>
    /// <param name="value">The value stored in the successful result.</param>
    [Theory]
    [InlineData(42)]
    [InlineData(0)]
    public void ToOptionPreservesSuccess(int value)
    {
        Result<int, string> result = value;

        var option = result.ToOption();

        Assert.Equal<int?>(value, option.Match<int?>(actual => actual, () => null));
    }

    /// <summary>
    /// Verifies that conversion to an option discards an error and returns None.
    /// </summary>
    [Fact]
    public void ToOptionDiscardsError()
    {
        Result<int, string> result = "failure";

        var option = result.ToOption();

        Assert.Null(option.Match<int?>(value => value, () => null));
    }
}
