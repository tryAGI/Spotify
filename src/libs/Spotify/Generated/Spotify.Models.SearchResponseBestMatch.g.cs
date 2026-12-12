
#nullable enable

namespace Spotify
{
    /// <summary>
    /// When `best_match=true`, returns at most one item matching the query across all requested item types.
    /// </summary>
    public sealed partial class SearchResponseBestMatch
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Spotify.ItemsItem>? Items { get; set; }

        /// <summary>
        /// Raw JSON properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, global::System.Text.Json.JsonElement> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, global::System.Text.Json.JsonElement>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResponseBestMatch" /> class.
        /// </summary>
        /// <param name="items"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchResponseBestMatch(
            global::System.Collections.Generic.IList<global::Spotify.ItemsItem>? items)
        {
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchResponseBestMatch" /> class.
        /// </summary>
        public SearchResponseBestMatch()
        {
        }

    }
}