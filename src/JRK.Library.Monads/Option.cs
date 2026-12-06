namespace JRK.Library.Monads;

/// <summary>
/// Wraps values in an option and exposes the shared marker used to create an empty option.
/// </summary>
public static class Option
{
    /// <summary>
    /// Wraps a value in an option.
    /// </summary>
    /// <typeparam name="T">The type of the value to wrap.</typeparam>
    /// <param name="value">The value to wrap.</param>
    public static Option<T> Some<T>(T value) => value;

    /// <summary>
    /// Gets the shared marker for an option with no value.
    /// </summary>
    public static None None => None.Instance;
    
    /// <summary>
    /// Wraps a value as the present case of an option.
    /// </summary>
    /// <typeparam name="T">The type of the value to wrap.</typeparam>
    /// <param name="value">The value to wrap in the option.</param>
    public static Option<T> ToSome<T>(this T value) => Some(value);
}

/// <summary>
/// Represents either a value of type <typeparamref name="T"/> or no value.
/// </summary>
/// <typeparam name="T">The type of value the option can contain.</typeparam>
/// <remarks>
/// The operations on this type treat a <see langword="null"/> case as absent.
/// </remarks>
public union Option<T>(T, None)
{
    /// <summary>
    /// Transforms the contained value and wraps the result in a new option.
    /// </summary>
    /// <typeparam name="U">The type of the transformed value.</typeparam>
    /// <param name="selector">The function to apply only when a value is present.</param>
    /// <returns>An option containing the transformed value, or an empty option if no value is present.</returns>
    public Option<U> Map<U>(Func<T, U> selector)
    {
        return this switch
        {
            T t => Option.Some(selector(t)),
            None or null => Option.None,
        };
    }

    /// <summary>
    /// Chains an operation that can itself return an empty option.
    /// </summary>
    /// <typeparam name="U">The type of value the resulting option can contain.</typeparam>
    /// <param name="selector">The function that receives the contained value and returns the next option.</param>
    /// <returns>The selector’s option, or an empty option if no input value is present.</returns>
    public Option<U> Bind<U>(Func<T, Option<U>> selector)
    {
        return this switch
        {
            T t => selector(t),
            None or null => Option.None
        };
    }

    /// <summary>
    /// Produces a result by invoking the handler for the option’s current case.
    /// </summary>
    /// <typeparam name="U">The result type shared by both handlers.</typeparam>
    /// <param name="some">The handler that receives the contained value.</param>
    /// <param name="none">The handler to invoke when no value is present.</param>
    /// <returns>The result of the selected handler.</returns>
    public U Match<U>(Func<T, U> some, Func<U> none)
    {
        return this switch
        {
            T t => some(t),
            None or null => none()
        };
    }

    /// <summary>
    /// Runs the action for a present or absent value without returning a value.
    /// </summary>
    /// <param name="some">The action that receives the value when it is present.</param>
    /// <param name="none">The action to run when the option is empty or contains <see langword="null"/>.</param>
    public void Switch(Action<T> some, Action none)
    {
        switch (this)
        {
            case null or None:
                none();
                break;
            case T value:
                some(value);
                break;
        }    
    }
    
    
    
}