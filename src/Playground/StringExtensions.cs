using JRK.Library.Monads;

namespace Playground;


public static class MiscExtensions
{
    public static Option<T> NullOption<T>(this T? source) where T : class
    {
        return source == null ?  Option.None : source;
    }
    
    public static Option<T> NullOption<T>(this T? source) where T : struct
    {
        return source == null ?  Option.None : source.Value;
    }
}

public static class StringExtensions
{
    extension(string? source)
    {
        public Option<string> NullOrWhitespaceOption()
        {
            return string.IsNullOrWhiteSpace(source) ? Option.None : source;
        }

        public Option<string> StringOrEmptyOption()
        {
            return string.IsNullOrEmpty(source) ? Option.None : source;
        }
        
        

        /// <summary>
        /// Try to apply the given range to a string and returns an options
        /// </summary>
        /// <param name="startIndex"></param>
        /// <param name="length"></param>
        /// <returns>An option with based on the range</returns>
        /// <remarks>If the string is null or range is out of range <see cref="None"/></remarks>
        public Option<string> SubstringOption(int startIndex, int? length = null)
        {
            return source
                .NullOption()
                .Bind(x =>
                {
                    Func<string, string> converter;
                    
                    if (length == null)
                    {
                        converter = s => s[startIndex..];
                    }
                    else
                    {
                        converter = s => s.Substring(startIndex, length.Value);
                    }
                    return x.ConvertTo(converter).ToOption();
                });
        }
    }
}