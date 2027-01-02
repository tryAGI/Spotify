
#nullable enable

namespace Spotify
{
    /// <summary>
    /// Albums may be restricted by market, subscription type, or explicit-content settings. `age_verification_required` means age verification is needed; `payment_required` means payment is needed to play the album.<br/>
    /// Additional reasons may be added in the future.
    /// </summary>
    public enum AlbumRestrictionObjectReason
    {
        /// <summary>
        ///
        /// </summary>
        AgeVerificationRequired,
        /// <summary>
        ///
        /// </summary>
        Explicit,
        /// <summary>
        ///
        /// </summary>
        Market,
        /// <summary>
        ///
        /// </summary>
        PaymentRequired,
        /// <summary>
        ///
        /// </summary>
        Product,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AlbumRestrictionObjectReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AlbumRestrictionObjectReason value)
        {
            return value switch
            {
                AlbumRestrictionObjectReason.AgeVerificationRequired => "age_verification_required",
                AlbumRestrictionObjectReason.Explicit => "explicit",
                AlbumRestrictionObjectReason.Market => "market",
                AlbumRestrictionObjectReason.PaymentRequired => "payment_required",
                AlbumRestrictionObjectReason.Product => "product",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AlbumRestrictionObjectReason? ToEnum(string value)
        {
            return value switch
            {
                "age_verification_required" => AlbumRestrictionObjectReason.AgeVerificationRequired,
                "explicit" => AlbumRestrictionObjectReason.Explicit,
                "market" => AlbumRestrictionObjectReason.Market,
                "payment_required" => AlbumRestrictionObjectReason.PaymentRequired,
                "product" => AlbumRestrictionObjectReason.Product,
                _ => null,
            };
        }
    }
}