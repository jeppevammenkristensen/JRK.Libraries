using System.Diagnostics;

namespace JRK.Library.Monads;

/// <summary>
/// Represents the outcome of an operation as either a success value or an error value.
/// </summary>
/// <typeparam name="TOk">The type of the value produced on success.</typeparam>
/// <typeparam name="TError">The type of the value describing a failure.</typeparam>
public union Result<TOk, TError>(TOk, TError)
{
    /// <summary>
    /// Gets whether the contained value matches the success type.
    /// </summary>
    public bool IsOK => this is TOk;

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
    public Result<UOk, TError> Map<UOk>(Func<TOk, UOk> map)
    {
        return this switch
        {
            TError error => error,
            TOk ok => map(ok),
            null => throw new UnreachableException()
        };
    }

    /// <summary>
    /// Chains an operation that can fail, skipping it when the current result contains an error.
    /// </summary>
    /// <typeparam name="UOk">The success type of the next operation.</typeparam>
    /// <param name="bind">The function that receives the success value and returns the next result.</param>
    /// <returns>The result of the next operation or a result containing the original error.</returns>
    public Result<UOk, TError> Bind<UOk>(Func<TOk, Result<UOk, TError>> bind)
    {
        return this switch
        {
            TOk ok => bind(ok),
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
    public Result<TOk, UError> MapError<UError>(Func<TError, UError> error)
    {
        return this switch
        {
            TOk t => t,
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
    public TValue Match<TValue>(Func<TOk, TValue> okMapper, Func<TError, TValue> error)
    {
        return this switch
        {
            TError e => error(e),
            TOk o => okMapper(o),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}