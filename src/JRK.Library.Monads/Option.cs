namespace JRK.Library.Monads;

public static class Option
{
    public static Option<T> Some<T>(T value) => value;
    public static None None => None.Instance;
}

public union Option<T>(T, None)
{
    public Option<U> Map<U>(Func<T, U> selector)
    {
        return this switch
        {
            T t => Option.Some(selector(t)),
            None or null => Option.None,
        };
    }

    public Option<U> Bind<U>(Func<T, Option<U>> selector)
    {
        return this switch
        {
            T t => selector(t),
            None or null => Option.None
        };
    }

    public U Match<U>(Func<T, U> some, Func<U> none)
    {
        return this switch
        {
            T t => some(t),
            None or null => none()
        };
    }
}