
#nullable enable

namespace Spotify
{
    /// <summary>
    /// The object type.
    /// </summary>
    public enum EpisodeBaseVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Episode,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EpisodeBaseVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EpisodeBaseVariant2Type value)
        {
            return value switch
            {
                EpisodeBaseVariant2Type.Episode => "episode",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EpisodeBaseVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "episode" => EpisodeBaseVariant2Type.Episode,
                _ => null,
            };
        }
    }
}