
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class LocalAlbumObject
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("album_type")]
        public string? AlbumType { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("images")]
        public global::System.Collections.Generic.IList<global::Spotify.ImageObject>? Images { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("release_date")]
        public string? ReleaseDate { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("release_date_precision")]
        public string? ReleaseDatePrecision { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Spotify.JsonConverters.LocalAlbumObjectTypeJsonConverter))]
        public global::Spotify.LocalAlbumObjectType? Type { get; set; }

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
        /// Initializes a new instance of the <see cref="LocalAlbumObject" /> class.
        /// </summary>
        /// <param name="albumType"></param>
        /// <param name="artists"></param>
        /// <param name="availableMarkets"></param>
        /// <param name="externalUrls"></param>
        /// <param name="href"></param>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="images"></param>
        /// <param name="releaseDate"></param>
        /// <param name="releaseDatePrecision"></param>
        /// <param name="type"></param>
        /// <param name="uri"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public LocalAlbumObject(
            string? albumType,
            global::System.Collections.Generic.IList<global::Spotify.LocalArtistObject>? artists,
            global::System.Collections.Generic.IList<string>? availableMarkets,
            global::Spotify.ExternalUrlObject? externalUrls,
            string? href,
            string? id,
            string? name,
            global::System.Collections.Generic.IList<global::Spotify.ImageObject>? images,
            string? releaseDate,
            string? releaseDatePrecision,
            global::Spotify.LocalAlbumObjectType? type,
            string? uri)
        {
            this.AlbumType = albumType;
            this.Artists = artists;
            this.AvailableMarkets = availableMarkets;
            this.ExternalUrls = externalUrls;
            this.Href = href;
            this.Id = id;
            this.Name = name;
            this.Images = images;
            this.ReleaseDate = releaseDate;
            this.ReleaseDatePrecision = releaseDatePrecision;
            this.Type = type;
            this.Uri = uri;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalAlbumObject" /> class.
        /// </summary>
        public LocalAlbumObject()
        {
        }

    }
}