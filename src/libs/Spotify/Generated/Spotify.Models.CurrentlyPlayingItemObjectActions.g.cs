
#nullable enable

namespace Spotify
{
    /// <summary>
    /// Allows to update the user interface based on which playback actions are available within the current context.
    /// </summary>
    public sealed partial class CurrentlyPlayingItemObjectActions
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disallows")]
        public global::Spotify.DisallowsObject? Disallows { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentlyPlayingItemObjectActions" /> class.
        /// </summary>
        /// <param name="disallows"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CurrentlyPlayingItemObjectActions(
            global::Spotify.DisallowsObject? disallows)
        {
            this.Disallows = disallows;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentlyPlayingItemObjectActions" /> class.
        /// </summary>
        public CurrentlyPlayingItemObjectActions()
        {
        }

    }
}