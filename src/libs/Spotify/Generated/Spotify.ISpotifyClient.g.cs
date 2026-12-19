
#nullable enable

namespace Spotify
{
    /// <summary>
    /// This OpenAPI specification describes the Personal tier of the Spotify Web API. Use it for apps on the Personal tier and as the default when the tier is unknown. A Client ID alone does not identify the tier. To check it, select the app in the [Developer Dashboard](https://developer.spotify.com/dashboard).<br/>
    /// Web API requests need a valid access token obtained through [OAuth 2.0](https://developer.spotify.com/personal/documentation/web-api/concepts/authorization). The base URI is `https://api.spotify.com/v1`.<br/>
    /// See [Access tiers](https://developer.spotify.com/documentation/web-api/concepts/access-tiers) to compare Personal and Business. For more information, see the [Personal Web API docs](https://developer.spotify.com/personal/documentation/web-api) or visit the [Spotify for Developers community forum](https://community.spotify.com/t5/Spotify-for-Developers/bd-p/Spotify_Developer).<br/>
    /// If no httpClient is provided, a new one will be created.<br/>
    /// If no baseUri is provided, the default baseUri from OpenAPI spec will be used.
    /// </summary>
    public partial interface ISpotifyClient : global::System.IDisposable
    {
        /// <summary>
        /// The HttpClient instance.
        /// </summary>
        public global::System.Net.Http.HttpClient HttpClient { get; }

        /// <summary>
        /// The base URL for the API.
        /// </summary>
        public System.Uri? BaseUri { get; }

        /// <summary>
        /// The authorizations to use for the requests.
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.EndPointAuthorization> Authorizations { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the response content should be read as a string.
        /// True by default in debug builds, false otherwise.
        /// When false, successful responses are deserialized directly from the response stream for better performance.
        /// Error responses are always read as strings regardless of this setting,
        /// ensuring <see cref="ApiException.ResponseBody"/> is populated.
        /// </summary>
        public bool ReadResponseAsString { get; set; }
        /// <summary>
        /// Client-wide request defaults such as headers, query parameters, retries, and timeout.
        /// </summary>
        public global::Spotify.AutoSDKClientOptions Options { get; }


        /// <summary>
        ///
        /// </summary>
        global::System.Text.Json.Serialization.JsonSerializerContext JsonSerializerContext { get; set; }


        /// <summary>
        ///
        /// </summary>
        public AlbumsClient Albums { get; }

        /// <summary>
        ///
        /// </summary>
        public ArtistsClient Artists { get; }

        /// <summary>
        ///
        /// </summary>
        public AudiobooksClient Audiobooks { get; }

        /// <summary>
        ///
        /// </summary>
        public ChaptersClient Chapters { get; }

        /// <summary>
        ///
        /// </summary>
        public EpisodesClient Episodes { get; }

        /// <summary>
        ///
        /// </summary>
        public LibraryClient Library { get; }

        /// <summary>
        ///
        /// </summary>
        public PlayerClient Player { get; }

        /// <summary>
        ///
        /// </summary>
        public PlaylistsClient Playlists { get; }

        /// <summary>
        ///
        /// </summary>
        public SearchClient Search { get; }

        /// <summary>
        ///
        /// </summary>
        public ShowsClient Shows { get; }

        /// <summary>
        ///
        /// </summary>
        public TracksClient Tracks { get; }

        /// <summary>
        ///
        /// </summary>
        public UsersClient Users { get; }

    }
}