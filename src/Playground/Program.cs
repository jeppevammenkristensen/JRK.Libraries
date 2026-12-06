using JRK.Library.Monads;
using Playground;

await Test.Calculate()
    .BindAsync(async i => (Result<int,string>)(i < 50 ? "Error" : i))
    .SwitchAsync(async i => Console.WriteLine(i), async s =>  Console.WriteLine(s));


var r2 = "1234abcde"
    .NullOrWhitespaceOption()
    .Bind(x => x.SubstringOption(0,4))
    .Match(y => y.ParseToResult<int>().MapError(e => e.Message), () => "No string");
    

Console.WriteLine(r2.Match(y => y.ToString(), s => s));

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