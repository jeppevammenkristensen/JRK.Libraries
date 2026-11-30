using System.Runtime.InteropServices.ObjectiveC;

namespace JRK.Library.Monads;

/// <summary>
/// Identifies the absence of a value in an option. Use <see cref="Option.None"/> to obtain the shared marker.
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