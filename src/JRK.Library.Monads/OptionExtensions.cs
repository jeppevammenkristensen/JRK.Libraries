namespace JRK.Library.Monads;

public static class OptionExtensions
{
    extension<T>(Task<Option<T>> source)
    {
        public async Task<Option<U>> MapAsync<U>(Func<T, U> selector)
        {
            var option = await source;
            return option.Map(selector);
        }

        public async Task<Option<U>> MapAsync<U>(Func<T, Task<U>> selector)
        {
            var option = await source;
            return option switch
            {
                T t => await selector(t),
                None or null => Option.None
            };
        }

        public async Task<Option<U>> BindAsync<U>(Func<T, Option<U>> selector)
        {
            var option = await source;
            return option.Bind(selector);
        }
        
        public async Task<Option<U>> BindAsync<U>(Func<T, Task<Option<U>>> selector)
        {
            var option = await source;
            return option switch
            {
                T t => await selector(t),
                None or null => Option.None
            };
        }

        public async Task<U> MatchAsync<U>(Func<T, U> some, Func<U> none)
        {
            var option = await source;
            return option.Match(some, none);
        }
        
        public async Task<U> MatchAsync<U>(Func<T, Task<U>> some, Func<Task<U>> none)
        {
            var option = await source;
            return option switch
            {
                T t => await some(t),
                None or null => await none()
            };
        }
    }
}