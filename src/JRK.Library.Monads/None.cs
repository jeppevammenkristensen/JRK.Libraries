namespace JRK.Library.Monads;

public class None
{
    private None()
    {
        
    }
    
    internal static None Instance { get; } = new None();
}