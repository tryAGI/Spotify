
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CurrentlyPlayingItemObject
    {
        /// <summary>
        /// A Context Object. Can be `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("context")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.ContextObject, object>))]
        public global::Spotify.OneOf<global::Spotify.ContextObject, object>? Context { get; set; }

        /// <summary>
        /// Unix Millisecond Timestamp when playback state was last changed (play, pause, skip, scrub, new song, etc.).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("timestamp")]
        public long? Timestamp { get; set; }

        /// <summary>
        /// Progress into the currently playing track or episode. Can be `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("progress_ms")]
        public int? ProgressMs { get; set; }

        /// <summary>
        /// If something is currently playing, return `true`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_playing")]
        public bool? IsPlaying { get; set; }

        /// <summary>
        /// The currently playing track or episode. Can be `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("item")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.TrackObject?, global::Spotify.EpisodeObject?, object>))]
        public global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.EpisodeObject?, object>? Item { get; set; }

        /// <summary>
        /// The object type of the currently playing item. Can be one of `track`, `episode`, `ad` or `unknown`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("currently_playing_type")]
        public string? CurrentlyPlayingType { get; set; }

        /// <summary>
        /// Allows to update the user interface based on which playback actions are available within the current context.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actions")]
        public global::Spotify.CurrentlyPlayingItemObjectActions? Actions { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentlyPlayingItemObject" /> class.
        /// </summary>
        /// <param name="context">
        /// A Context Object. Can be `null`.
        /// </param>
        /// <param name="timestamp">
        /// Unix Millisecond Timestamp when playback state was last changed (play, pause, skip, scrub, new song, etc.).
        /// </param>
        /// <param name="progressMs">
        /// Progress into the currently playing track or episode. Can be `null`.
        /// </param>
        /// <param name="isPlaying">
        /// If something is currently playing, return `true`.
        /// </param>
        /// <param name="item">
        /// The currently playing track or episode. Can be `null`.
        /// </param>
        /// <param name="currentlyPlayingType">
        /// The object type of the currently playing item. Can be one of `track`, `episode`, `ad` or `unknown`.
        /// </param>
        /// <param name="actions">
        /// Allows to update the user interface based on which playback actions are available within the current context.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CurrentlyPlayingItemObject(
            global::Spotify.OneOf<global::Spotify.ContextObject, object>? context,
            long? timestamp,
            int? progressMs,
            bool? isPlaying,
            global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.EpisodeObject?, object>? item,
            string? currentlyPlayingType,
            global::Spotify.CurrentlyPlayingItemObjectActions? actions)
        {
            this.Context = context;
            this.Timestamp = timestamp;
            this.ProgressMs = progressMs;
            this.IsPlaying = isPlaying;
            this.Item = item;
            this.CurrentlyPlayingType = currentlyPlayingType;
            this.Actions = actions;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentlyPlayingItemObject" /> class.
        /// </summary>
        public CurrentlyPlayingItemObject()
        {
        }

    }
}