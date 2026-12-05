using JRK.Library.Monads;


var r2 = "A3E436D2-C687-4C87-B949-9D08C7F5EFF".ConvertTo(x => Guid.Parse(x))
    .Match(x => x.ToString(), x => $"Failed to parse it {x.Message}");

Console.WriteLine(r2);

/// <summary>
/// Supplies an asynchronous success result for the playground's result chaining and matching example.
/// </summary>
public static class Test
{
    /// <summary>
    /// Simulates asynchronous work by waiting briefly before returning a fixed success value.
    /// </summary>
    /// <returns>A task that completes with a result containing the integer 45.</returns>
    public static async Task<Result<int, string>> Calculate()
    {
        await Task.Delay(100);
        return 45;
    }
}