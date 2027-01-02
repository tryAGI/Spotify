#nullable enable

namespace Spotify
{
    public partial interface ILibraryClient
    {
        /// <summary>
        /// Save Items to Library<br/>
        /// Add one or more items to the current user's library. Tracks, albums, episodes, shows, and audiobooks require `user-library-modify`; artists and users require `user-follow-modify`; playlists require `playlist-modify-public`. A mixed request requires every scope that applies to its URIs.
        /// </summary>
        /// <param name="uris">
        /// A comma-separated list of [Spotify URIs](/documentation/web-api/concepts/spotify-uris-ids). Maximum: 40 URIs.<br/>
        /// Supported URI types:<br/>
        /// - `spotify:track:{id}`<br/>
        /// - `spotify:album:{id}`<br/>
        /// - `spotify:episode:{id}`<br/>
        /// - `spotify:show:{id}`<br/>
        /// - `spotify:audiobook:{id}`<br/>
        /// - `spotify:artist:{id}`<br/>
        /// - `spotify:user:{id}`<br/>
        /// - `spotify:playlist:{id}`<br/>
        /// Example: spotify:track:7a3LWj5xSFhFRYmztS8wgK,spotify:album:4aawyAB9vmqN3uQ7FjRGTy
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Spotify.ApiException"></exception>
        global::System.Threading.Tasks.Task SaveLibraryItemsAsync(
            string uris,
            global::Spotify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Save Items to Library<br/>
        /// Add one or more items to the current user's library. Tracks, albums, episodes, shows, and audiobooks require `user-library-modify`; artists and users require `user-follow-modify`; playlists require `playlist-modify-public`. A mixed request requires every scope that applies to its URIs.
        /// </summary>
        /// <param name="uris">
        /// A comma-separated list of [Spotify URIs](/documentation/web-api/concepts/spotify-uris-ids). Maximum: 40 URIs.<br/>
        /// Supported URI types:<br/>
        /// - `spotify:track:{id}`<br/>
        /// - `spotify:album:{id}`<br/>
        /// - `spotify:episode:{id}`<br/>
        /// - `spotify:show:{id}`<br/>
        /// - `spotify:audiobook:{id}`<br/>
        /// - `spotify:artist:{id}`<br/>
        /// - `spotify:user:{id}`<br/>
        /// - `spotify:playlist:{id}`<br/>
        /// Example: spotify:track:7a3LWj5xSFhFRYmztS8wgK,spotify:album:4aawyAB9vmqN3uQ7FjRGTy
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Spotify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Spotify.AutoSDKHttpResponse> SaveLibraryItemsAsResponseAsync(
            string uris,
            global::Spotify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}