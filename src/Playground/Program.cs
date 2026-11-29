using JRK.Library.Monads;

var match = await Test.Calculate()
    .BindAsync(x => Task.FromResult(x > 100 ? Option.Some(x) : Option.None))
    .MapAsync(x => x * 100)
    .MatchAsync(t =>
    {
        try
        {
            return Task.FromResult(t);
        }
        catch (Exception exception)
        {
            return Task.FromException<int>(exception);
        }
    }, () => Task.FromResult(-1));

Console.WriteLine(match);




public static class Test
{
    public static async Task<Option<int>> Calculate()
    {
        await Task.Delay(100);
        return Option.Some(101);
    }
}