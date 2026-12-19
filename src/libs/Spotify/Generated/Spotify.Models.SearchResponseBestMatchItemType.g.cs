
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchResponseBestMatchItemType
    {
        /// <summary>
        ///
        /// </summary>
        Track,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchResponseBestMatchItemTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchResponseBestMatchItemType value)
        {
            return value switch
            {
                SearchResponseBestMatchItemType.Track => "track",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchResponseBestMatchItemType? ToEnum(string value)
        {
            return value switch
            {
                "track" => SearchResponseBestMatchItemType.Track,
                _ => null,
            };
        }
    }
}