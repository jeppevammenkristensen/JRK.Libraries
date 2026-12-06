// ReSharper disable InconsistentNaming
namespace JRK.Library.Monads;

/// <summary>
/// Provides operations for transforming, chaining, and matching options returned by tasks.
/// </summary>
public static class OptionExtensions
{
    /// <summary>
    /// Awaits the source task before operating on its resulting option.
    /// </summary>
    /// <typeparam name="T">The type of value the source option can contain.</typeparam>
    /// <param name="source">The task that produces the option to operate on.</param>
    extension<T>(Task<Option<T>> source)
    {
        /// <summary>
        /// Awaits the source option and transforms its contained value with a synchronous function.
        /// </summary>
        /// <typeparam name="U">The type of the transformed value.</typeparam>
        /// <param name="selector">The function to apply only when the source option contains a value.</param>
        /// <returns>A task yielding the transformed value as an option, or an empty option if no value is present.</returns>
        public async Task<Option<U>> MapAsync<U>(Func<T, U> selector)
        {
            var option = await source;
            return option.Map(selector);
        }

        /// <summary>
        /// Awaits the source option and, if it contains a value, awaits the transformation of that value.
        /// </summary>
        /// <typeparam name="U">The type of the transformed value.</typeparam>
        /// <param name="selector">The function that starts an asynchronous transformation of the contained value.</param>
        /// <returns>A task yielding the transformed value as an option, or an empty option if no value is present.</returns>
        public async Task<Option<U>> MapAsync<U>(Func<T, Task<U>> selector)
        {
            var option = await source;
            return option switch
            {
                T t => await selector(t),
                None or null => Option.None
            };
        }

        /// <summary>
        /// Awaits the source option and chains a synchronous operation that returns another option.
        /// </summary>
        /// <typeparam name="U">The type of value the resulting option can contain.</typeparam>
        /// <param name="selector">The function that receives the contained value and returns the next option.</param>
        /// <returns>A task yielding the option returned by the selector, or an empty option if no input value is present.</returns>
        public async Task<Option<U>> BindAsync<U>(Func<T, Option<U>> selector)
        {
            var option = await source;
            return option.Bind(selector);
        }
        
        /// <summary>
        /// Awaits the source option and, if it contains a value, awaits the next option.
        /// </summary>
        /// <typeparam name="U">The type of value the resulting option can contain.</typeparam>
        /// <param name="selector">The function that receives the contained value and returns a task producing the next option.</param>
        /// <returns>A task yielding the option produced by the selector, or an empty option if no input value is present.</returns>
        public async Task<Option<U>> BindAsync<U>(Func<T, Task<Option<U>>> selector)
        {
            var option = await source;
            return option switch
            {
                T t => await selector(t),
                None or null => Option.None
            };
        }

        /// <summary>
        /// Awaits the source option and invokes the synchronous handler for its case.
        /// </summary>
        /// <typeparam name="U">The result type shared by both handlers.</typeparam>
        /// <param name="some">The handler that receives the contained value.</param>
        /// <param name="none">The handler to invoke when no value is present.</param>
        /// <returns>A task yielding the result of the selected handler.</returns>
        public async Task<U> MatchAsync<U>(Func<T, U> some, Func<U> none)
        {
            var option = await source;
            return option.Match(some, none);
        }
        
        /// <summary>
        /// Awaits the source option and then awaits the asynchronous handler for its case.
        /// </summary>
        /// <typeparam name="U">The result type shared by both handlers.</typeparam>
        /// <param name="some">The asynchronous handler that receives the contained value.</param>
        /// <param name="none">The asynchronous handler to invoke when no value is present.</param>
        /// <returns>A task yielding the result of the selected handler.</returns>
        public async Task<U> MatchAsync<U>(Func<T, Task<U>> some, Func<Task<U>> none)
        {
            var option = await source;
            return option switch
            {
                T t => await some(t),
                None or null => await none()
            };
        }

        /// <summary>
        /// Awaits the source option and invokes the synchronous handler for its case.
        /// </summary>
        /// <param name="some">The action that receives the contained value.</param>
        /// <param name="none">The action to invoke when no value is present.</param>
        /// <returns>A task that completes after the selected action runs.</returns>
        public async Task SwitchAsync(Action<T> some, Action none)
        {
            (await source).Switch(some, none);
        }

        /// <summary>
        /// Awaits the source option and then awaits the asynchronous handler for its case.
        /// </summary>
        /// <param name="some">The asynchronous action that receives the contained value.</param>
        /// <param name="none">The asynchronous action to invoke when no value is present.</param>
        /// <returns>A task that completes after the selected action finishes.</returns>
        public async Task SwitchAsync(Func<T, Task> some, Func<Task> none)
        {
            switch (await source)
            {
                case null or None:
                    await none();
                    break;
                case T value:
                    await some(value);
                    break;
            }
        }
    }
}