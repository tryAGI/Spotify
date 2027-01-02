
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public enum LocalTrackObjectType
    {
        /// <summary>
        ///
        /// </summary>
        Track,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class LocalTrackObjectTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this LocalTrackObjectType value)
        {
            return value switch
            {
                LocalTrackObjectType.Track => "track",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static LocalTrackObjectType? ToEnum(string value)
        {
            return value switch
            {
                "track" => LocalTrackObjectType.Track,
                _ => null,
            };
        }
    }
}