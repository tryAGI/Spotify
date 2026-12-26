
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PlaylistCatalogTrackObjectVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("is_local")]
        public bool? IsLocal { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaylistCatalogTrackObjectVariant2" /> class.
        /// </summary>
        /// <param name="isLocal"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PlaylistCatalogTrackObjectVariant2(
            bool? isLocal)
        {
            this.IsLocal = isLocal;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlaylistCatalogTrackObjectVariant2" /> class.
        /// </summary>
        public PlaylistCatalogTrackObjectVariant2()
        {
        }

    }
}