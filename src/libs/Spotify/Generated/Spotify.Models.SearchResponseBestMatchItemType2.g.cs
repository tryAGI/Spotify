
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchResponseBestMatchItemType2
    {
        /// <summary>
        ///
        /// </summary>
        Artist,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchResponseBestMatchItemType2Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchResponseBestMatchItemType2 value)
        {
            return value switch
            {
                SearchResponseBestMatchItemType2.Artist => "artist",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchResponseBestMatchItemType2? ToEnum(string value)
        {
            return value switch
            {
                "artist" => SearchResponseBestMatchItemType2.Artist,
                _ => null,
            };
        }
    }
}