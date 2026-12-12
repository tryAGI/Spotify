
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum LocalAlbumObjectType
    {
        /// <summary>
        ///
        /// </summary>
        Album,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LocalAlbumObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LocalAlbumObjectType value)
        {
            return value switch
            {
                LocalAlbumObjectType.Album => "album",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LocalAlbumObjectType? ToEnum(string value)
        {
            return value switch
            {
                "album" => LocalAlbumObjectType.Album,
                _ => null,
            };
        }
    }
}