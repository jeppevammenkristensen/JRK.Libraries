using System.Diagnostics;

namespace JRK.Library.Monads;

/// <summary>
/// Provides operations for transforming, chaining, and matching results returned by tasks.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Awaits the source task before operating on its resulting success or error.
    /// </summary>
    /// <typeparam name="TOk">The type of the source success value.</typeparam>
    /// <typeparam name="TError">The type of the source error value.</typeparam>
    /// <param name="source">The task that produces the result to operate on.</param>
    extension<TOk, TError>(Task<Result<TOk, TError>> source)
    {
        /// <summary>
        /// Awaits the source result and transforms its success value with a synchronous function.
        /// </summary>
        /// <typeparam name="TNextOk">The type of the transformed success value.</typeparam>
        /// <param name="map">The function to apply to a success value.</param>
        /// <returns>A task yielding the transformed success or the original error.</returns>
        public async Task<Result<TNextOk, TError>> MapAsync<TNextOk>(Func<TOk, TNextOk> map)
        {
            return (await source).Map(map);
        }

        /// <summary>
        /// Awaits the source result and, on success, awaits the transformation of its value.
        /// </summary>
        /// <typeparam name="TNextOk">The type of the transformed success value.</typeparam>
        /// <param name="map">The function that starts the asynchronous transformation of a success value.</param>
        /// <returns>A task yielding the transformed success or the original error.</returns>
        public async Task<Result<TNextOk, TError>> MapAsync<TNextOk>(Func<TOk, Task<TNextOk>> map)
        {
            var result = await source;
            return result switch
            {
                TError error => error,
                TOk ok => await map(ok),
                null => throw new UnreachableException()
            };
        }

        /// <summary>
        /// Awaits the source result and chains a synchronous operation only on success.
        /// </summary>
        /// <typeparam name="TNextOk">The success type of the next operation.</typeparam>
        /// <param name="bind">The function that receives the success value and returns the next result.</param>
        /// <returns>A task yielding the next result or the original error.</returns>
        public async Task<Result<TNextOk, TError>> BindAsync<TNextOk>(Func<TOk, Result<TNextOk, TError>> bind)
        {
            return (await source).Bind(bind);
        }

        /// <summary>
        /// Awaits the source result and chains an asynchronous operation only on success.
        /// </summary>
        /// <typeparam name="TNextOk">The success type of the next operation.</typeparam>
        /// <param name="bind">The function that receives the success value and starts the next operation.</param>
        /// <returns>A task yielding the next result or the original error.</returns>
        public async Task<Result<TNextOk, TError>> BindAsync<TNextOk>(Func<TOk, Task<Result<TNextOk, TError>>> bind)
        {
            var result = await source;
            return result switch
            {
                TOk ok => await bind(ok),
                TError error => error,
                null => throw new UnreachableException()
            };
        }

        /// <summary>
        /// Awaits the source result and transforms its error value with a synchronous function.
        /// </summary>
        /// <typeparam name="TNextError">The type of the transformed error value.</typeparam>
        /// <param name="map">The function to apply to an error value.</param>
        /// <returns>A task yielding the original success or the transformed error.</returns>
        public async Task<Result<TOk, TNextError>> MapErrorAsync<TNextError>(Func<TError, TNextError> map)
        {
            return (await source).MapError(map);
        }

        /// <summary>
        /// Awaits the source result and, on error, awaits the transformation of its error value.
        /// </summary>
        /// <typeparam name="TNextError">The type of the transformed error value.</typeparam>
        /// <param name="map">The function that starts the asynchronous transformation of an error value.</param>
        /// <returns>A task yielding the original success or the transformed error.</returns>
        public async Task<Result<TOk, TNextError>> MapErrorAsync<TNextError>(Func<TError, Task<TNextError>> map)
        {
            var result = await source;
            return result switch
            {
                TOk ok => ok,
                TError error => await map(error),
                _ => throw new UnreachableException()
            };
        }

        /// <summary>
        /// Awaits the source result and invokes the synchronous handler for its outcome.
        /// </summary>
        /// <typeparam name="TValue">The return type shared by both handlers.</typeparam>
        /// <param name="ok">The handler that receives the success value.</param>
        /// <param name="error">The handler that receives the error value.</param>
        /// <returns>A task yielding the value returned by the selected handler.</returns>
        public async Task<TValue> MatchAsync<TValue>(Func<TOk, TValue> ok, Func<TError, TValue> error)
        {
            return (await source).Match(ok, error);
        }

        /// <summary>
        /// Awaits the source result and then awaits the asynchronous handler for its outcome.
        /// </summary>
        /// <typeparam name="TValue">The result type shared by both handlers.</typeparam>
        /// <param name="ok">The asynchronous handler that receives the success value.</param>
        /// <param name="error">The asynchronous handler that receives the error value.</param>
        /// <returns>A task yielding the value produced by the selected handler.</returns>
        public async Task<TValue> MatchAsync<TValue>(Func<TOk, Task<TValue>> ok, Func<TError, Task<TValue>> error)
        {
            var result = await source;
            return await result.Match(ok, error);
        }

        /// <summary>
        /// Awaits the source result and invokes the synchronous handler for its outcome.
        /// </summary>
        /// <param name="ok">The action that receives the success value.</param>
        /// <param name="error">The action that receives the error value.</param>
        /// <returns>A task that completes after the selected action runs.</returns>
        public async Task SwitchAsync(Action<TOk> ok, Action<TError> error)
        {
            (await source).Switch(ok, error);
        }

        /// <summary>
        /// Awaits the source result and then awaits the asynchronous handler for its outcome.
        /// </summary>
        /// <param name="ok">The asynchronous action that receives the success value.</param>
        /// <param name="error">The asynchronous action that receives the error value.</param>
        /// <returns>A task that completes after the selected action finishes.</returns>
        public async Task SwitchAsync(Func<TOk, Task> ok, Func<TError, Task> error)
        {
            switch (await source)
            {
                case TError errorValue:
                    await error(errorValue);
                    break;
                case TOk value:
                    await ok(value);
                    break;
            }
        }

        /// <summary>
        /// Awaits the source result and returns its success value or computes a fallback from its error.
        /// </summary>
        /// <param name="elseMapper">The synchronous function invoked only when the result contains an error.</param>
        /// <returns>A task yielding the success value or the fallback.</returns>
        public async Task<TOk> GetOrElseAsync(Func<TError, TOk> elseMapper)
        {
            return (await source).GetOrElse(elseMapper);
        }

        /// <summary>
        /// Awaits the source result and returns its success value or awaits a fallback computed from its error.
        /// </summary>
        /// <param name="elseMapper">The asynchronous function invoked only when the result contains an error.</param>
        /// <returns>A task yielding the success value or the fallback.</returns>
        public async Task<TOk> GetOrElseAsync(Func<TError, Task<TOk>> elseMapper)
        {
            var result = await source;
            return await result.Match(Task.FromResult, elseMapper);
        }
    }
}
