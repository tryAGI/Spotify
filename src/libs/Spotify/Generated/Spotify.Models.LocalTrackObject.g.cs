
#nullable enable

namespace Spotify
{
    /// <summary>
    /// A local file in a playlist. Catalog identifiers and links are unavailable.
    /// </summary>
    public sealed partial class LocalTrackObject
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("album")]
        public global::Spotify.LocalAlbumObject? Album { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("artists")]
        public global::System.Collections.Generic.IList<global::Spotify.LocalArtistObject>? Artists { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("available_markets")]
        public global::System.Collections.Generic.IList<string>? AvailableMarkets { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disc_number")]
        public int? DiscNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("duration_ms")]
        public int? DurationMs { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("explicit")]
        public bool? Explicit { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("external_ids")]
        public global::Spotify.ExternalIdObject? ExternalIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("external_urls")]
        public global::Spotify.ExternalUrlObject? ExternalUrls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("href")]
        public string? Href { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_local")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool IsLocal { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("track_number")]
        public int? TrackNumber { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Spotify.JsonConverters.LocalTrackObjectTypeJsonConverter))]
        public global::Spotify.LocalTrackObjectType Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uri")]
        public string? Uri { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalTrackObject" /> class.
        /// </summary>
        /// <param name="isLocal"></param>
        /// <param name="album"></param>
        /// <param name="artists"></param>
        /// <param name="availableMarkets"></param>
        /// <param name="discNumber"></param>
        /// <param name="durationMs"></param>
        /// <param name="explicit"></param>
        /// <param name="externalIds"></param>
        /// <param name="externalUrls"></param>
        /// <param name="href"></param>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="trackNumber"></param>
        /// <param name="type"></param>
        /// <param name="uri"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LocalTrackObject(
            bool isLocal,
            global::Spotify.LocalAlbumObject? album,
            global::System.Collections.Generic.IList<global::Spotify.LocalArtistObject>? artists,
            global::System.Collections.Generic.IList<string>? availableMarkets,
            int? discNumber,
            int? durationMs,
            bool? @explicit,
            global::Spotify.ExternalIdObject? externalIds,
            global::Spotify.ExternalUrlObject? externalUrls,
            string? href,
            string? id,
            string? name,
            int? trackNumber,
            global::Spotify.LocalTrackObjectType type,
            string? uri)
        {
            this.Album = album;
            this.Artists = artists;
            this.AvailableMarkets = availableMarkets;
            this.DiscNumber = discNumber;
            this.DurationMs = durationMs;
            this.Explicit = @explicit;
            this.ExternalIds = externalIds;
            this.ExternalUrls = externalUrls;
            this.Href = href;
            this.Id = id;
            this.Name = name;
            this.IsLocal = isLocal;
            this.TrackNumber = trackNumber;
            this.Type = type;
            this.Uri = uri;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalTrackObject" /> class.
        /// </summary>
        public LocalTrackObject()
        {
        }

    }
}