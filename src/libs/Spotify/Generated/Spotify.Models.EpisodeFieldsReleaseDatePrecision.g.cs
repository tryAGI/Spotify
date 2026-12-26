
#nullable enable

namespace Spotify
{
    /// <summary>
    /// The precision with which `release_date` value is known.<br/>
    /// Example: day
    /// </summary>
    public enum EpisodeFieldsReleaseDatePrecision
    {
        /// <summary>
        ///
        /// </summary>
        Day,
        /// <summary>
        ///
        /// </summary>
        Month,
        /// <summary>
        ///
        /// </summary>
        Year,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EpisodeFieldsReleaseDatePrecisionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EpisodeFieldsReleaseDatePrecision value)
        {
            return value switch
            {
                EpisodeFieldsReleaseDatePrecision.Day => "day",
                EpisodeFieldsReleaseDatePrecision.Month => "month",
                EpisodeFieldsReleaseDatePrecision.Year => "year",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EpisodeFieldsReleaseDatePrecision? ToEnum(string value)
        {
            return value switch
            {
                "day" => EpisodeFieldsReleaseDatePrecision.Day,
                "month" => EpisodeFieldsReleaseDatePrecision.Month,
                "year" => EpisodeFieldsReleaseDatePrecision.Year,
                _ => null,
            };
        }
    }
}