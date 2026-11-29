namespace JRK.Library.Monads;

/// <summary>
/// Represents the case of an option that contains no value.
/// </summary>
public class None
{
    private None()
    {
        
    }
    
    /// <summary>
    /// Gets the shared instance used to represent an absent value.
    /// </summary>
    internal static None Instance { get; } = new None();
}