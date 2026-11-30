using JRK.Library.Monads;

var match = await Test.Calculate();

var res = match
    .Bind<int>(x => x == 42 ? 42 : $"Sad panda {x}")
    .Match(x => $"I found {x}", x => x);

Console.WriteLine(res);
        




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