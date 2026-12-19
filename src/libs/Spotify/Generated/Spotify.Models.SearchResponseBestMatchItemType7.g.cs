
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchResponseBestMatchItemType7
    {
        /// <summary>
        ///
        /// </summary>
        Audiobook,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchResponseBestMatchItemType7Extensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchResponseBestMatchItemType7 value)
        {
            return value switch
            {
                SearchResponseBestMatchItemType7.Audiobook => "audiobook",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchResponseBestMatchItemType7? ToEnum(string value)
        {
            return value switch
            {
                "audiobook" => SearchResponseBestMatchItemType7.Audiobook,
                _ => null,
            };
        }
    }
}