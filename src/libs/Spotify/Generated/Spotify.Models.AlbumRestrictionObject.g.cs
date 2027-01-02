
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AlbumRestrictionObject
    {
        /// <summary>
        /// Albums may be restricted by market, subscription type, or explicit-content settings. `age_verification_required` means age verification is needed; `payment_required` means payment is needed to play the album.<br/>
        /// Additional reasons may be added in the future.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Spotify.JsonConverters.AlbumRestrictionObjectReasonJsonConverter))]
        public global::Spotify.AlbumRestrictionObjectReason? Reason { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AlbumRestrictionObject" /> class.
        /// </summary>
        /// <param name="reason">
        /// Albums may be restricted by market, subscription type, or explicit-content settings. `age_verification_required` means age verification is needed; `payment_required` means payment is needed to play the album.<br/>
        /// Additional reasons may be added in the future.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AlbumRestrictionObject(
            global::Spotify.AlbumRestrictionObjectReason? reason)
        {
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AlbumRestrictionObject" /> class.
        /// </summary>
        public AlbumRestrictionObject()
        {
        }

    }
}