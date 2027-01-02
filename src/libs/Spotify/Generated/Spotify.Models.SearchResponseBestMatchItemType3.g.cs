
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchResponseBestMatchItemType3
    {
        /// <summary>
        ///
        /// </summary>
        Album,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchResponseBestMatchItemType3Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchResponseBestMatchItemType3 value)
        {
            return value switch
            {
                SearchResponseBestMatchItemType3.Album => "album",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchResponseBestMatchItemType3? ToEnum(string value)
        {
            return value switch
            {
                "album" => SearchResponseBestMatchItemType3.Album,
                _ => null,
            };
        }
    }
}