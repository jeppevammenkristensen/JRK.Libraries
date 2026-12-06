using Xunit;

namespace JRK.Library.Monads.Tests;

/// <summary>
/// Verifies how asynchronous result operations handle success and error values.
/// </summary>
public sealed class ResultExtensionsTests
{
    /// <summary>
    /// Verifies that both overloads select the correct handler and that the asynchronous handler is awaited.
    /// </summary>
    /// <param name="isSuccess">Whether the source contains a success or an error.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SwitchAsyncRunsOnlyTheSelectedHandler(bool isSuccess)
    {
        Result<int, string> result = 42;
        if (!isSuccess)
            result = "failure";

        var source = Task.FromResult(result);
        var expected = isSuccess ? "ok: 42" : "error: failure";
        var calls = new List<string>();
        var handlerCompletion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        await source.SwitchAsync(
            ok => calls.Add($"ok: {ok}"),
            error => calls.Add($"error: {error}"));
        Assert.Equal(expected, Assert.Single(calls));
        calls.Clear();

        var operation = source.SwitchAsync(
            ok =>
            {
                calls.Add($"ok: {ok}");
                return handlerCompletion.Task;
            },
            error =>
            {
                calls.Add($"error: {error}");
                return handlerCompletion.Task;
            });

        Assert.False(operation.IsCompleted);
        handlerCompletion.SetResult();
        await operation;
        Assert.Equal(expected, Assert.Single(calls));
    }

    /// <summary>
    /// Verifies that synchronous and asynchronous success callbacks can be chained without invoking error callbacks.
    /// </summary>
    [Fact]
    public async Task SuccessFlowsThroughBothCallbackKinds()
    {
        Func<string, int> unexpectedError = _ => throw new InvalidOperationException("Unexpected synchronous error callback.");
        Func<int, Result<long, string>> increment = ok => (long)ok + 1;

        var value = await Task.FromResult<Result<int, string>>(2)
            .MapAsync(ok => ok + 1)
            .MapAsync(ok => Task.FromResult(ok * 2))
            .BindAsync(increment)
            .BindAsync(ok => Task.FromResult<Result<long, string>>(ok * 2))
            .MapErrorAsync(unexpectedError)
            .MapErrorAsync(_ => Task.FromException<int>(new InvalidOperationException("Unexpected asynchronous error callback.")))
            .MatchAsync(ok => Task.FromResult(ok),
                _ => Task.FromException<long>(new InvalidOperationException("Unexpected error result.")));

        Assert.Equal(14L, value);
    }

    /// <summary>
    /// Verifies that error values bypass success callbacks and can be transformed by both callback kinds.
    /// </summary>
    [Fact]
    public async Task ErrorSkipsSuccessCallbacksAndCanBeMapped()
    {
        Func<int, int> unexpectedMap = _ => throw new InvalidOperationException("Unexpected synchronous success callback.");
        Func<int, Result<int, string>> unexpectedBind = _ => throw new InvalidOperationException("Unexpected synchronous bind callback.");

        var value = await Task.FromResult<Result<int, string>>("failure")
            .MapAsync(unexpectedMap)
            .MapAsync(_ => Task.FromException<int>(new InvalidOperationException("Unexpected asynchronous success callback.")))
            .BindAsync(unexpectedBind)
            .BindAsync(_ => Task.FromException<Result<int, string>>(new InvalidOperationException("Unexpected asynchronous bind callback.")))
            .MapErrorAsync(error => $"original {error}")
            .MapErrorAsync(error => Task.FromResult($"{error}!"))
            .MatchAsync(_ => throw new InvalidOperationException("Unexpected success result."), error => error);

        Assert.Equal("original failure!", value);
    }

    /// <summary>
    /// Verifies that an error produced by an asynchronous bind reaches the error handler unchanged.
    /// </summary>
    [Fact]
    public async Task AsyncBindCanReturnAnError()
    {
        var value = await Task.FromResult<Result<int, string>>(2)
            .BindAsync(_ => Task.FromResult<Result<int, string>>("bind failed"))
            .MatchAsync(ok => Task.FromResult(ok.ToString()), error => Task.FromResult(error));

        Assert.Equal("bind failed", value);
    }

    /// <summary>
    /// Verifies that a successful result bypasses a synchronous fallback.
    /// </summary>
    [Fact]
    public async Task GetOrElseAsyncReturnsSuccessWithoutCallingSynchronousFallback()
    {
        Func<string, int> unexpectedFallback = _ => throw new InvalidOperationException("Unexpected fallback.");

        var value = await Task.FromResult<Result<int, string>>(42).GetOrElseAsync(unexpectedFallback);

        Assert.Equal(42, value);
    }

    /// <summary>
    /// Verifies that a synchronous fallback receives the error and supplies the returned value.
    /// </summary>
    [Fact]
    public async Task GetOrElseAsyncComputesSynchronousFallbackFromError()
    {
        var value = await Task.FromResult<Result<int, string>>("failure")
            .GetOrElseAsync(error => error.Length);

        Assert.Equal(7, value);
    }

    /// <summary>
    /// Verifies that a successful result bypasses an asynchronous fallback.
    /// </summary>
    [Fact]
    public async Task GetOrElseAsyncReturnsSuccessWithoutCallingAsynchronousFallback()
    {
        Func<string, Task<int>> unexpectedFallback = _ => throw new InvalidOperationException("Unexpected fallback.");

        var value = await Task.FromResult<Result<int, string>>(42).GetOrElseAsync(unexpectedFallback);

        Assert.Equal(42, value);
    }

    /// <summary>
    /// Verifies that an asynchronous fallback receives the error and its result is awaited.
    /// </summary>
    [Fact]
    public async Task GetOrElseAsyncAwaitsAsynchronousFallbackFromError()
    {
        var value = await Task.FromResult<Result<int, string>>("failure")
            .GetOrElseAsync(async error =>
            {
                await Task.Yield();
                return error.Length;
            });

        Assert.Equal(7, value);
    }
}
