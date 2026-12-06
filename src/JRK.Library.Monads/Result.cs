using System.Diagnostics;
// ReSharper disable InconsistentNaming

namespace JRK.Library.Monads;

/// <summary>
/// Provides extension methods for wrapping success and error values in results.
/// </summary>
public static class Result
{
    /// <summary>
    /// Wraps a value as a successful result.
    /// </summary>
    /// <typeparam name="TOk">The type of the success value.</typeparam>
    /// <typeparam name="TError">The type the result uses to represent errors.</typeparam>
    /// <param name="source">The value to store as the success.</param>
    public static Result<TOk, TError> ResultFrom<TOk, TError>(this TOk source)
    {
        return source;
    }

    /// <summary>
    /// Wraps an error as a failed result.
    /// </summary>
    /// <typeparam name="TOk">The type the result uses to represent success.</typeparam>
    /// <typeparam name="TError">The type of the error value.</typeparam>
    /// <param name="error">The value to store as the error.</param>
    public static Result<TOk, TError> ResultFromError<TOk, TError>(this TError error)
    {
        return error;
    }
}

/// <summary>
/// Represents the outcome of an operation as either a success value or an error value.
/// </summary>
/// <typeparam name="TOK">The type of the value produced on success.</typeparam>
/// <typeparam name="TError">The type of the value describing a failure.</typeparam>
public union Result<TOK, TError>(TOK, TError)
{
    /// <summary>
    /// Gets whether the contained value matches the success type.
    /// </summary>
    public bool IsOK => this is TOK;

    /// <summary>
    /// Gets whether the contained value matches the error type.
    /// </summary>
    public bool IsError => this is TError;

    /// <summary>
    /// Transforms the success value while preserving an error unchanged.
    /// </summary>
    /// <typeparam name="UOk">The type of the transformed success value.</typeparam>
    /// <param name="map">The function that transforms the success value.</param>
    /// <returns>A result containing the transformed success value or the original error.</returns>
    public Result<UOk, TError> Map<UOk>(Func<TOK, UOk> map)
    {
        return this switch
        {
            TError error => error,
            TOK ok => map(ok),
            null => throw new UnreachableException()
        };
    }

    /// <summary>
    /// Chains an operation that can fail, skipping it when the current result contains an error.
    /// </summary>
    /// <typeparam name="UOk">The success type of the next operation.</typeparam>
    /// <param name="bind">The function that receives the success value and returns the next result.</param>
    /// <returns>The result of the next operation or a result containing the original error.</returns>
    public Result<UOk, TError> Bind<UOk>(Func<TOK, Result<UOk, TError>> bind)
    {
        return this switch
        {
            TOK ok => bind(ok),
            TError e => e,
            null => throw new UnreachableException()
        };
    }

    /// <summary>
    /// Transforms the error value while preserving a success unchanged.
    /// </summary>
    /// <typeparam name="UError">The type of the transformed error value.</typeparam>
    /// <param name="error">The function that transforms the error value.</param>
    /// <returns>A result containing the original success value or the transformed error.</returns>
    public Result<TOK, UError> MapError<UError>(Func<TError, UError> error)
    {
        return this switch
        {
            TOK t => t,
            TError e => error(e),
            _ => throw new UnreachableException()
        };
    }

    /// <summary>
    /// Invokes the handler for the current outcome and returns its value.
    /// </summary>
    /// <typeparam name="TValue">The return type shared by both handlers.</typeparam>
    /// <param name="okMapper">The handler that receives the success value.</param>
    /// <param name="error">The handler that receives the error value.</param>
    /// <returns>The value returned by the selected handler.</returns>
    public TValue Match<TValue>(Func<TOK, TValue> okMapper, Func<TError, TValue> error)
    {
        return this switch
        {
            TError e => error(e),
            TOK o => okMapper(o),
            _ => throw new UnreachableException()
        };
    }
    
    /// <summary>
    /// Runs the action for the success or error value without returning a value.
    /// </summary>
    /// <param name="ok">The action to run when the result contains a success value.</param>
    /// <param name="error">The action to run when the result contains an error value.</param>
    public void Switch(Action<TOK> ok, Action<TError> error)
    {
        switch (this)
        {
            case TError errorValue:
                error(errorValue);
                break;
            case TOK value:
                ok(value);
                break;
        }    
    }

    /// <summary>
    /// Returns the success value unchanged or computes a fallback from the error.
    /// </summary>
    /// <param name="elseMapper">The function invoked only when the result contains an error.</param>
    /// <returns>The success value or the fallback returned by <paramref name="elseMapper"/>.</returns>
    public TOK GetOrElse(Func<TError, TOK> elseMapper)
    {
        return this switch
        {
            TError error => elseMapper(error),
            TOK ok => ok,
            _ => throw new UnreachableException()
        };
    }

    /// <summary>
    /// Returns the current result if it is successful; otherwise, computes a fallback result from the error.
    /// </summary>
    /// <param name="errorMapper">The function that receives the error value and returns a fallback result.</param>
    /// <returns>The original success result or the result returned by <paramref name="errorMapper"/>.</returns>
    public Result<TOK, TError> OrElse(Func<TError, Result<TOK, TError>> errorMapper)
    {
        return this switch
        {
            TError error => errorMapper(error),
            TOK ok => ok,
            _ => throw new UnreachableException()
        };
    }

    /// <summary>
    /// Converts the result to an option, preserving a success value and discarding an error.
    /// </summary>
    /// <returns>An option containing the success value, or <see cref="Option.None"/> on error.</returns>
    public Option<TOK> ToOption()
    {
        return Match(x => x.ToSome(), _ =>  Option.None);
    }
}