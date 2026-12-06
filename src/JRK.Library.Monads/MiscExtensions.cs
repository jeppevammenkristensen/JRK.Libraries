using JRK.Library.Monads;

namespace Playground;

/// <summary>
/// Converts nullable reference types and nullable value types into options.
/// </summary>
public static class MiscExtensions
{
    /// <summary>
    /// Wraps a non-null reference in an option.
    /// </summary>
    /// <typeparam name="T">The type of the reference to wrap.</typeparam>
    /// <param name="source">The reference to convert, which may be <see langword="null"/>.</param>
    /// <returns>An option containing the reference, or <see cref="Option.None"/> if it is null.</returns>
    public static Option<T> NullOption<T>(this T? source) where T : class
    {
        return source == null ?  Option.None : source;
    }
    
    /// <summary>
    /// Wraps the underlying value of a nullable value type in an option.
    /// </summary>
    /// <typeparam name="T">The underlying non-nullable value type.</typeparam>
    /// <param name="source">The nullable value to convert.</param>
    /// <returns>An option containing the underlying value, or <see cref="Option.None"/> if it is absent.</returns>
    public static Option<T> NullOption<T>(this T? source) where T : struct
    {
        return source == null ?  Option.None : source.Value;
    }
}