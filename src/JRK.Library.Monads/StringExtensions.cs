using JRK.Library.Monads;

namespace Playground;

/// <summary>
/// Provides option-based operations for filtering strings and extracting substrings.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Operates on a string that may be absent.
    /// </summary>
    /// <param name="source">The string to inspect or slice, which may be <see langword="null"/>.</param>
    extension(string? source)
    {
        /// <summary>
        /// Treats null, empty, and whitespace-only strings as absent.
        /// </summary>
        /// <returns>
        /// An option containing the original string if it contains a non-whitespace character;
        /// otherwise, <see cref="Option.None"/>.
        /// </returns>
        public Option<string> NullOrWhitespaceOption()
        {
            return string.IsNullOrWhiteSpace(source) ? Option.None : source;
        }

        /// <summary>
        /// Treats null and empty strings as absent, but preserves whitespace-only strings.
        /// </summary>
        /// <returns>An option containing the original string if it is non-empty; otherwise, <see cref="Option.None"/>.</returns>
        public Option<string> StringOrEmptyOption()
        {
            return string.IsNullOrEmpty(source) ? Option.None : source;
        }
        
        

        /// <summary>
        /// Extracts a substring without throwing when the requested range is invalid.
        /// </summary>
        /// <param name="startIndex">The zero-based index at which to start the substring.</param>
        /// <param name="length">The number of characters to extract, or <see langword="null"/> to take the rest of the string.</param>
        /// <returns>
        /// An option containing the substring, or <see cref="Option.None"/> if the source is null or the range is invalid.
        /// </returns>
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