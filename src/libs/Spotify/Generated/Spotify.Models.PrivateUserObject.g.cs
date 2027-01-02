
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PrivateUserObject
    {
        /// <summary>
        /// A public, immutable identifier for the user's account. Use this field rather than `id` for account linking.<br/>
        /// Example: aB3dE5fG7h
        /// </summary>
        /// <example>aB3dE5fG7h</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_id")]
        public string? AccountId { get; set; }

        /// <summary>
        /// The name displayed on the user's profile. `null` if not available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }

        /// <summary>
        /// Known external URLs for this user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("external_urls")]
        public global::Spotify.ExternalUrlObject? ExternalUrls { get; set; }

        /// <summary>
        /// A link to the Web API endpoint for this user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("href")]
        public string? Href { get; set; }

        /// <summary>
        /// The [Spotify user ID](/documentation/web-api/concepts/spotify-uris-ids) for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// The user's profile image.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("images")]
        public global::System.Collections.Generic.IList<global::Spotify.ImageObject>? Images { get; set; }

        /// <summary>
        /// The object type: "user"
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// The [Spotify URI](/documentation/web-api/concepts/spotify-uris-ids) for the user.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("uri")]
        public string? Uri { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PrivateUserObject" /> class.
        /// </summary>
        /// <param name="accountId">
        /// A public, immutable identifier for the user's account. Use this field rather than `id` for account linking.<br/>
        /// Example: aB3dE5fG7h
        /// </param>
        /// <param name="displayName">
        /// The name displayed on the user's profile. `null` if not available.
        /// </param>
        /// <param name="externalUrls">
        /// Known external URLs for this user.
        /// </param>
        /// <param name="href">
        /// A link to the Web API endpoint for this user.
        /// </param>
        /// <param name="id">
        /// The [Spotify user ID](/documentation/web-api/concepts/spotify-uris-ids) for the user.
        /// </param>
        /// <param name="images">
        /// The user's profile image.
        /// </param>
        /// <param name="type">
        /// The object type: "user"
        /// </param>
        /// <param name="uri">
        /// The [Spotify URI](/documentation/web-api/concepts/spotify-uris-ids) for the user.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PrivateUserObject(
            string? accountId,
            string? displayName,
            global::Spotify.ExternalUrlObject? externalUrls,
            string? href,
            string? id,
            global::System.Collections.Generic.IList<global::Spotify.ImageObject>? images,
            string? type,
            string? uri)
        {
            this.AccountId = accountId;
            this.DisplayName = displayName;
            this.ExternalUrls = externalUrls;
            this.Href = href;
            this.Id = id;
            this.Images = images;
            this.Type = type;
            this.Uri = uri;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PrivateUserObject" /> class.
        /// </summary>
        public PrivateUserObject()
        {
        }

    }
}