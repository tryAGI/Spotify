
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchResponseBestMatchItemType6
    {
        /// <summary>
        ///
        /// </summary>
        Episode,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchResponseBestMatchItemType6Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchResponseBestMatchItemType6 value)
        {
            return value switch
            {
                SearchResponseBestMatchItemType6.Episode => "episode",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchResponseBestMatchItemType6? ToEnum(string value)
        {
            return value switch
            {
                "episode" => SearchResponseBestMatchItemType6.Episode,
                _ => null,
            };
        }
    }
}