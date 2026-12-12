
#nullable enable

namespace Spotify
{
    /// <summary>
    /// The object type: "track".
    /// </summary>
    public enum TrackBaseType
    {
        /// <summary>
        /// "track".
        /// </summary>
        Track,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class TrackBaseTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this TrackBaseType value)
        {
            return value switch
            {
                TrackBaseType.Track => "track",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static TrackBaseType? ToEnum(string value)
        {
            return value switch
            {
                "track" => TrackBaseType.Track,
                _ => null,
            };
        }
    }
}