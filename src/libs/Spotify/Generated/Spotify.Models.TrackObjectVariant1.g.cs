
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class TrackObjectVariant1
    {
        /// <summary>
        /// The album on which the track appears. The album object includes a link in `href` to full information about the album.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("album")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Spotify.JsonConverters.SimplifiedAlbumObjectJsonConverter))]
        public global::Spotify.SimplifiedAlbumObject? Album { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TrackObjectVariant1" /> class.
        /// </summary>
        /// <param name="album">
        /// The album on which the track appears. The album object includes a link in `href` to full information about the album.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TrackObjectVariant1(
            global::Spotify.SimplifiedAlbumObject? album)
        {
            this.Album = album;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TrackObjectVariant1" /> class.
        /// </summary>
        public TrackObjectVariant1()
        {
        }

    }
}