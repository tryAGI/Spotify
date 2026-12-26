
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum LocalArtistObjectType
    {
        /// <summary>
        ///
        /// </summary>
        Artist,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LocalArtistObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LocalArtistObjectType value)
        {
            return value switch
            {
                LocalArtistObjectType.Artist => "artist",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LocalArtistObjectType? ToEnum(string value)
        {
            return value switch
            {
                "artist" => LocalArtistObjectType.Artist,
                _ => null,
            };
        }
    }
}