namespace JRK.Library.Monads.Analyzers.Sample;

/// <summary>
/// Shows how to use a specific value type with the monad analyzer enabled.
/// </summary>
public static class Examples
{
    /// <summary>
    /// Gets an option containing text rather than an unspecified object.
    /// </summary>
    public static Option<string> Text => Option.Some("example");

    // Uncomment to produce JRK0001:
    // public static Option<object?> Invalid => Option.None;
}