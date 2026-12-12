
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CurrentlyPlayingContextObjectVariant2
    {
        /// <summary>
        /// The device that is currently active.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("device")]
        public global::Spotify.DeviceObject? Device { get; set; }

        /// <summary>
        /// off, track, context
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("repeat_state")]
        public string? RepeatState { get; set; }

        /// <summary>
        /// If shuffle is on or off.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("shuffle_state")]
        public bool? ShuffleState { get; set; }

        /// <summary>
        /// Whether Smart Shuffle is on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("smart_shuffle")]
        public bool? SmartShuffle { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentlyPlayingContextObjectVariant2" /> class.
        /// </summary>
        /// <param name="device">
        /// The device that is currently active.
        /// </param>
        /// <param name="repeatState">
        /// off, track, context
        /// </param>
        /// <param name="shuffleState">
        /// If shuffle is on or off.
        /// </param>
        /// <param name="smartShuffle">
        /// Whether Smart Shuffle is on.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CurrentlyPlayingContextObjectVariant2(
            global::Spotify.DeviceObject? device,
            string? repeatState,
            bool? shuffleState,
            bool? smartShuffle)
        {
            this.Device = device;
            this.RepeatState = repeatState;
            this.ShuffleState = shuffleState;
            this.SmartShuffle = smartShuffle;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentlyPlayingContextObjectVariant2" /> class.
        /// </summary>
        public CurrentlyPlayingContextObjectVariant2()
        {
        }

    }
}