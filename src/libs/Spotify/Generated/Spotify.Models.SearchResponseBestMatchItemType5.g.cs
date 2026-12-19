
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchResponseBestMatchItemType5
    {
        /// <summary>
        ///
        /// </summary>
        Show,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchResponseBestMatchItemType5Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchResponseBestMatchItemType5 value)
        {
            return value switch
            {
                SearchResponseBestMatchItemType5.Show => "show",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchResponseBestMatchItemType5? ToEnum(string value)
        {
            return value switch
            {
                "show" => SearchResponseBestMatchItemType5.Show,
                _ => null,
            };
        }
    }
}