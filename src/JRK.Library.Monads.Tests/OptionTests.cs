using Xunit;

namespace JRK.Library.Monads.Tests;

/// <summary>
/// Verifies how synchronous and asynchronous option operations handle present and absent values.
/// </summary>
public sealed class OptionTests
{
    /// <summary>
    /// Verifies that both overloads select the correct handler and that the asynchronous handler is awaited.
    /// </summary>
    /// <param name="hasValue">Whether the source contains a value or is empty.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SwitchAsyncRunsOnlyTheSelectedHandler(bool hasValue)
    {
        Option<int> option = Option.None;
        if (hasValue)
            option = Option.Some(42);

        var source = Task.FromResult(option);
        var expected = hasValue ? "some: 42" : "none";
        var calls = new List<string>();
        var handlerCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        await source.SwitchAsync(
            some => calls.Add($"some: {some}"),
            () => calls.Add("none"));
        Assert.Equal(expected, Assert.Single(calls));
        calls.Clear();

        var operation = source.SwitchAsync(
            some =>
            {
                calls.Add($"some: {some}");
                return handlerCompletion.Task;
            },
            () =>
            {
                calls.Add("none");
                return handlerCompletion.Task;
            });

        Assert.False(operation.IsCompleted);
        handlerCompletion.SetResult();
        await operation;
        Assert.Equal(expected, Assert.Single(calls));
    }

    /// <summary>
    /// Verifies that synchronous operations transform a value and select only the present-value handler.
    /// </summary>
    [Fact]
    public void SomeFlowsThroughSynchronousOperations()
    {
        var value = Option.Some(2)
            .Map(value => value + 1)
            .Bind(value => Option.Some((long)value * 2))
            .Match(value => value, () => throw new InvalidOperationException("Unexpected None."));

        Assert.Equal(6L, value);
    }

    /// <summary>
    /// Verifies that an empty option bypasses synchronous selectors and selects the empty-case handler.
    /// </summary>
    [Fact]
    public void NoneSkipsSynchronousSelectors()
    {
        Option<int> none = Option.None;

        var value = none
            .Map<int>(_ => throw new InvalidOperationException("Unexpected map callback."))
            .Bind<int>(_ => throw new InvalidOperationException("Unexpected bind callback."))
            .Match(_ => throw new InvalidOperationException("Unexpected Some."), () => "empty");

        Assert.Equal("empty", value);
    }

    /// <summary>
    /// Verifies that a synchronous bind can replace a present value with an empty option.
    /// </summary>
    [Fact]
    public void SynchronousBindCanReturnNone()
    {
        var value = Option.Some(2)
            .Bind<int>(_ => Option.None)
            .Match(_ => throw new InvalidOperationException("Unexpected Some."), () => "empty");

        Assert.Equal("empty", value);
    }

    /// <summary>
    /// Verifies that a present value flows through both callback overloads of the task-based operations.
    /// </summary>
    [Fact]
    public async Task SomeFlowsThroughBothAsyncCallbackKinds()
    {
        var result = Task.FromResult(Option.Some(2))
            .MapAsync(value => value + 1)
            .MapAsync(value => Task.FromResult(value * 2))
            .BindAsync(value => Option.Some((long)value + 1))
            .BindAsync(value => Task.FromResult(Option.Some(value * 2)));

        var synchronousMatch = await result.MatchAsync(
            value => value, () => throw new InvalidOperationException("Unexpected None."));
        var asynchronousMatch = await result.MatchAsync(
            value => Task.FromResult(value),
            () => Task.FromException<long>(new InvalidOperationException("Unexpected None.")));

        Assert.Equal(14L, synchronousMatch);
        Assert.Equal(14L, asynchronousMatch);
    }

    /// <summary>
    /// Verifies that an empty option bypasses both kinds of task-based selectors and selects the empty-case handlers.
    /// </summary>
    [Fact]
    public async Task NoneSkipsBothAsyncSelectorKinds()
    {
        Func<int, int> unexpectedMap = _ => throw new InvalidOperationException("Unexpected synchronous map callback.");
        Func<int, Option<int>> unexpectedBind = _ => throw new InvalidOperationException("Unexpected synchronous bind callback.");

        var result = Task.FromResult<Option<int>>(Option.None)
            .MapAsync(unexpectedMap)
            .MapAsync(_ => Task.FromException<int>(new InvalidOperationException("Unexpected asynchronous map callback.")))
            .BindAsync(unexpectedBind)
            .BindAsync(_ => Task.FromException<Option<int>>(new InvalidOperationException("Unexpected asynchronous bind callback.")));

        var synchronousMatch = await result.MatchAsync(
            _ => throw new InvalidOperationException("Unexpected Some."), () => "empty");
        var asynchronousMatch = await result.MatchAsync(
            _ => Task.FromException<string>(new InvalidOperationException("Unexpected Some.")),
            () => Task.FromResult("empty"));

        Assert.Equal("empty", synchronousMatch);
        Assert.Equal("empty", asynchronousMatch);
    }

    /// <summary>
    /// Verifies that an asynchronous bind can replace a present value with an empty option.
    /// </summary>
    [Fact]
    public async Task AsynchronousBindCanReturnNone()
    {
        var value = await Task.FromResult(Option.Some(2))
            .BindAsync(_ => Task.FromResult<Option<int>>(Option.None))
            .MatchAsync(_ => throw new InvalidOperationException("Unexpected Some."), () => "empty");

        Assert.Equal("empty", value);
    }
}
