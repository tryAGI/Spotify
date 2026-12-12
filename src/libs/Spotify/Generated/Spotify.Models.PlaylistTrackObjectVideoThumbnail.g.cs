
#nullable enable

namespace Spotify
{
    /// <summary>
    /// Video thumbnail information for this playlist entry.
    /// </summary>
    public sealed partial class PlaylistTrackObjectVideoThumbnail
    {
        /// <summary>
        /// The thumbnail URL, or `null` if none is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaylistTrackObjectVideoThumbnail" /> class.
        /// </summary>
        /// <param name="url">
        /// The thumbnail URL, or `null` if none is available.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PlaylistTrackObjectVideoThumbnail(
            string? url)
        {
            this.Url = url;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaylistTrackObjectVideoThumbnail" /> class.
        /// </summary>
        public PlaylistTrackObjectVideoThumbnail()
        {
        }

    }
}