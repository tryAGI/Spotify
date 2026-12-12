
#nullable enable

namespace Spotify
{
    /// <summary>
    /// The object type.
    /// </summary>
    public enum ShowEpisodeItemVariant2Type
    {
        /// <summary>
        ///
        /// </summary>
        Chapter,
        /// <summary>
        ///
        /// </summary>
        Episode,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ShowEpisodeItemVariant2TypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ShowEpisodeItemVariant2Type value)
        {
            return value switch
            {
                ShowEpisodeItemVariant2Type.Chapter => "chapter",
                ShowEpisodeItemVariant2Type.Episode => "episode",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ShowEpisodeItemVariant2Type? ToEnum(string value)
        {
            return value switch
            {
                "chapter" => ShowEpisodeItemVariant2Type.Chapter,
                "episode" => ShowEpisodeItemVariant2Type.Episode,
                _ => null,
            };
        }
    }
}