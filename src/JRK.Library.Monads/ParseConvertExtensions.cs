namespace JRK.Library.Monads;

/// <summary>
/// Provides extensions for converting and parsing values into results or options.
/// </summary>
public static class ParseConvertExtensions
{
    /// <summary>
    /// Converts the source asynchronously and passes through the result, capturing any thrown exception as an error.
    /// </summary>
    /// <typeparam name="TSource">The type of the source value.</typeparam>
    /// <typeparam name="TResult">The type of the converted value.</typeparam>
    /// <param name="source">The value to convert.</param>
    /// <param name="mapper">The asynchronous function that converts the source into a result.</param>
    /// <returns>A task that yields the result returned by <paramref name="mapper"/> or an error containing the exception.</returns>
    public static async Task<Result<TResult, Exception>> ConvertToAsync<TSource, TResult>(this TSource source,
        Func<TSource,Task<Result<TResult,Exception>>> mapper)
    {
        try
        {
            return await mapper(source);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    /// <summary>
    /// Converts the source asynchronously, wrapping the converted value as a success or a thrown exception as an error.
    /// </summary>
    /// <typeparam name="TSource">The type of the source value.</typeparam>
    /// <typeparam name="TResult">The type of the converted value.</typeparam>
    /// <param name="source">The value to convert.</param>
    /// <param name="mapper">The asynchronous function that converts the source.</param>
    /// <returns>A task that yields a result containing the converted value or the exception.</returns>
    public static async Task<Result<TResult, Exception>> ConvertToAsync<TSource, TResult>(this TSource source,
        Func<TSource,Task<TResult>> mapper)
    {
        try
        {
            return await mapper(source);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    /// <summary>
    /// Converts the source, wrapping the converted value as a success or a thrown exception as an error.
    /// </summary>
    /// <typeparam name="TSource">The type of the source value.</typeparam>
    /// <typeparam name="TResult">The type of the converted value.</typeparam>
    /// <param name="source">The value to convert.</param>
    /// <param name="mapper">The function that converts the source.</param>
    /// <returns>A result containing the converted value or the exception.</returns>
    public static Result<TResult, Exception> ConvertTo<TSource, TResult>(this TSource source, Func<TSource, TResult> mapper)
    {
        try
        {   
            return mapper(source);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    /// <summary>
    /// Converts the source and passes through the result, capturing any thrown exception as an error.
    /// </summary>
    /// <typeparam name="TSource">The type of the source value.</typeparam>
    /// <typeparam name="TResult">The type of the converted value.</typeparam>
    /// <param name="source">The value to convert.</param>
    /// <param name="mapper">The function that converts the source into a result.</param>
    /// <returns>The result returned by <paramref name="mapper"/> or an error containing the exception.</returns>
    public static Result<TResult, Exception> ConvertTo<TSource, TResult>(this TSource source, Func<TSource, Result<TResult,Exception>> mapper)
    {
        try
        {
            return mapper(source);
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    /// <summary>
    /// Converts the source into an option without catching exceptions from the conversion.
    /// </summary>
    /// <typeparam name="TSource">The type of the source value.</typeparam>
    /// <typeparam name="TResult">The type of the converted value.</typeparam>
    /// <param name="source">The value to convert.</param>
    /// <param name="mapper">The function that converts the source into an option.</param>
    /// <returns>The option returned by <paramref name="mapper"/>.</returns>
    public static Option<TResult> ConvertToOption<TSource, TResult>(this TSource source, Func<TSource, Option<TResult>> mapper)
    {
        return mapper(source);
    }

    /// <summary>
    /// Parses the <see cref="source"/> to a the <see cref="TResult"/> type
    /// </summary>
    /// <param name="source">The source value</param>
    /// <param name="provider">An optional provider</param>
    /// <typeparam name="TResult">A type that implements the static <see cref="IParsable{TSelf}"/></typeparam> interface
    /// <returns>An <see cref="Option{TResult}"/></returns>
    public static Option<TResult> Parse<TResult>(this string source, IFormatProvider? provider = null) where TResult : IParsable<TResult>
    {
        return TResult.TryParse(source, provider, out var result) ? Option.Some(result) : Option.None;
    }
    
    /// <summary>
    /// Parses the <see cref="source"/> to a the <see cref="TResult"/> type
    /// </summary>
    /// <param name="source">The source value</param>
    /// <param name="provider">An optional provider</param>
    /// <typeparam name="TResult">A type that implements the static <see cref="IParsable{TSelf}"/></typeparam> interface
    /// <returns>An <see cref="Option{TResult}"/></returns>
    public static Result<TResult,Exception> ParseToResult<TResult>(this string source, IFormatProvider? provider = null) where TResult : IParsable<TResult>
    {
        return source.ConvertTo(x => TResult.Parse(source, provider));
        
    }
    
    
}