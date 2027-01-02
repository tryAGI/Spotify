
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        GenerationMode = global::System.Text.Json.Serialization.JsonSourceGenerationMode.Metadata
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ExternalUrlObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackRestrictionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumRestrictionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumRestrictionObjectReason), TypeInfoPropertyName = "AlbumRestrictionObjectReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeRestrictionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.ImageObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ImageObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistObjectType), TypeInfoPropertyName = "ArtistObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedArtistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedArtistObjectType), TypeInfoPropertyName = "SimplifiedArtistObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackObject), TypeInfoPropertyName = "TrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ExternalIdObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistUserObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ErrorObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedTrackObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.ArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingPlaylistObject), TypeInfoPropertyName = "PagingPlaylistObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingPlaylistObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedPlaylistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedPlaylistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAlbumObject), TypeInfoPropertyName = "PagingSimplifiedAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAlbumObject), TypeInfoPropertyName = "SimplifiedAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedTrackObject), TypeInfoPropertyName = "PagingSimplifiedTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedTrackObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingTrackObject), TypeInfoPropertyName = "PagingTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingTrackObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.TrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedShowObject), TypeInfoPropertyName = "PagingSimplifiedShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedShowObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedShowObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedShowObject), TypeInfoPropertyName = "SimplifiedShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedEpisodeObject), TypeInfoPropertyName = "PagingSimplifiedEpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedEpisodeObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedEpisodeObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedEpisodeObject), TypeInfoPropertyName = "SimplifiedEpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAudiobookObject), TypeInfoPropertyName = "PagingSimplifiedAudiobookObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAudiobookObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedAudiobookObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAudiobookObject), TypeInfoPropertyName = "SimplifiedAudiobookObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingArtistObject), TypeInfoPropertyName = "PagingArtistObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingArtistObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumObject), TypeInfoPropertyName = "AlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistOwnerObject), TypeInfoPropertyName = "PlaylistOwnerObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistTracksRefObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistUserObjectType), TypeInfoPropertyName = "PlaylistUserObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistOwnerObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackBaseType), TypeInfoPropertyName = "TrackBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackObjectVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBase), TypeInfoPropertyName = "EpisodeBase2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeFields))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBaseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBaseVariant2Type), TypeInfoPropertyName = "EpisodeBaseVariant2Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeFieldsReleaseDatePrecision), TypeInfoPropertyName = "EpisodeFieldsReleaseDatePrecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ResumePointObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.CopyrightObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CopyrightObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowBaseType), TypeInfoPropertyName = "ShowBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudiobookBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.AuthorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AuthorObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.NarratorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.NarratorObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudiobookBaseType), TypeInfoPropertyName = "AudiobookBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseAlbumType), TypeInfoPropertyName = "AlbumBaseAlbumType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseReleaseDatePrecision), TypeInfoPropertyName = "AlbumBaseReleaseDatePrecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseType), TypeInfoPropertyName = "AlbumBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SearchTypeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchTypeItem), TypeInfoPropertyName = "SearchTypeItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchIncludeExternal), TypeInfoPropertyName = "SearchIncludeExternal2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatch))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ItemsItem), TypeInfoPropertyName = "ItemsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>), TypeInfoPropertyName = "AllOfTrackObjectSearchResponseBestMatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType), TypeInfoPropertyName = "SearchResponseBestMatchItemType2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>), TypeInfoPropertyName = "AllOfArtistObjectSearchResponseBestMatchItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItem2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType2), TypeInfoPropertyName = "SearchResponseBestMatchItemType22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>), TypeInfoPropertyName = "AllOfAlbumObjectSearchResponseBestMatchItem32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItem3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType3), TypeInfoPropertyName = "SearchResponseBestMatchItemType32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>), TypeInfoPropertyName = "AllOfSimplifiedPlaylistObjectSearchResponseBestMatchItem42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItem4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType4), TypeInfoPropertyName = "SearchResponseBestMatchItemType42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>), TypeInfoPropertyName = "AllOfSimplifiedShowObjectSearchResponseBestMatchItem52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItem5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType5), TypeInfoPropertyName = "SearchResponseBestMatchItemType52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>), TypeInfoPropertyName = "AllOfSimplifiedEpisodeObjectSearchResponseBestMatchItem62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItem6))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType6), TypeInfoPropertyName = "SearchResponseBestMatchItemType62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>), TypeInfoPropertyName = "AllOfSimplifiedAudiobookObjectSearchResponseBestMatchItem72")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItem7))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType7), TypeInfoPropertyName = "SearchResponseBestMatchItemType72")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumRestrictionObjectReason?), TypeInfoPropertyName = "NullableAlbumRestrictionObjectReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistObjectType?), TypeInfoPropertyName = "NullableArtistObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedArtistObjectType?), TypeInfoPropertyName = "NullableSimplifiedArtistObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackObject?), TypeInfoPropertyName = "NullableTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingPlaylistObject?), TypeInfoPropertyName = "NullablePagingPlaylistObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAlbumObject?), TypeInfoPropertyName = "NullablePagingSimplifiedAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAlbumObject?), TypeInfoPropertyName = "NullableSimplifiedAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedTrackObject?), TypeInfoPropertyName = "NullablePagingSimplifiedTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingTrackObject?), TypeInfoPropertyName = "NullablePagingTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedShowObject?), TypeInfoPropertyName = "NullablePagingSimplifiedShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedShowObject?), TypeInfoPropertyName = "NullableSimplifiedShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedEpisodeObject?), TypeInfoPropertyName = "NullablePagingSimplifiedEpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedEpisodeObject?), TypeInfoPropertyName = "NullableSimplifiedEpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAudiobookObject?), TypeInfoPropertyName = "NullablePagingSimplifiedAudiobookObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAudiobookObject?), TypeInfoPropertyName = "NullableSimplifiedAudiobookObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingArtistObject?), TypeInfoPropertyName = "NullablePagingArtistObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumObject?), TypeInfoPropertyName = "NullableAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistOwnerObject?), TypeInfoPropertyName = "NullablePlaylistOwnerObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistUserObjectType?), TypeInfoPropertyName = "NullablePlaylistUserObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackBaseType?), TypeInfoPropertyName = "NullableTrackBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBase?), TypeInfoPropertyName = "NullableEpisodeBase2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBaseVariant2Type?), TypeInfoPropertyName = "NullableEpisodeBaseVariant2Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeFieldsReleaseDatePrecision?), TypeInfoPropertyName = "NullableEpisodeFieldsReleaseDatePrecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowBaseType?), TypeInfoPropertyName = "NullableShowBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudiobookBaseType?), TypeInfoPropertyName = "NullableAudiobookBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseAlbumType?), TypeInfoPropertyName = "NullableAlbumBaseAlbumType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseReleaseDatePrecision?), TypeInfoPropertyName = "NullableAlbumBaseReleaseDatePrecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseType?), TypeInfoPropertyName = "NullableAlbumBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchTypeItem?), TypeInfoPropertyName = "NullableSearchTypeItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchIncludeExternal?), TypeInfoPropertyName = "NullableSearchIncludeExternal2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ItemsItem?), TypeInfoPropertyName = "NullableItemsItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>?), TypeInfoPropertyName = "NullableAllOfTrackObjectSearchResponseBestMatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType?), TypeInfoPropertyName = "NullableSearchResponseBestMatchItemType2_3")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>?), TypeInfoPropertyName = "NullableAllOfArtistObjectSearchResponseBestMatchItem22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType2?), TypeInfoPropertyName = "NullableSearchResponseBestMatchItemType22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>?), TypeInfoPropertyName = "NullableAllOfAlbumObjectSearchResponseBestMatchItem32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType3?), TypeInfoPropertyName = "NullableSearchResponseBestMatchItemType32")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>?), TypeInfoPropertyName = "NullableAllOfSimplifiedPlaylistObjectSearchResponseBestMatchItem42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType4?), TypeInfoPropertyName = "NullableSearchResponseBestMatchItemType42")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>?), TypeInfoPropertyName = "NullableAllOfSimplifiedShowObjectSearchResponseBestMatchItem52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType5?), TypeInfoPropertyName = "NullableSearchResponseBestMatchItemType52")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>?), TypeInfoPropertyName = "NullableAllOfSimplifiedEpisodeObjectSearchResponseBestMatchItem62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType6?), TypeInfoPropertyName = "NullableSearchResponseBestMatchItemType62")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>?), TypeInfoPropertyName = "NullableAllOfSimplifiedAudiobookObjectSearchResponseBestMatchItem72")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchResponseBestMatchItemType7?), TypeInfoPropertyName = "NullableSearchResponseBestMatchItemType72")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ImageObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedPlaylistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.TrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedShowObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedEpisodeObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedAudiobookObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.CopyrightObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.AuthorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.NarratorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SearchTypeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ItemsItem>))]
    internal sealed partial class SearchSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SearchSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static SearchSourceGenerationContext Default { get; } = new(DefaultOptions);

        private SearchSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Spotify.JsonConverters.PagingPlaylistObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PagingSimplifiedAlbumObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PagingSimplifiedTrackObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PagingTrackObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PagingSimplifiedShowObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PagingSimplifiedEpisodeObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PagingSimplifiedAudiobookObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PagingArtistObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.PlaylistOwnerObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.TrackObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.SimplifiedEpisodeObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.EpisodeBaseJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.SimplifiedShowObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.SimplifiedAudiobookObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.SimplifiedAlbumObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.AlbumObjectJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.ItemsItemJsonConverter());
            options.Converters.Add(new global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>());
            options.Converters.Add(new global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>());
            options.Converters.Add(new global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>());
            options.Converters.Add(new global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>());
            options.Converters.Add(new global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>());
            options.Converters.Add(new global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>());
            options.Converters.Add(new global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>());
            options.Converters.Add(new global::Spotify.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Spotify.AlbumRestrictionObjectReason)

                    || typeToConvert == typeof(global::Spotify.AlbumRestrictionObjectReason?)

                    || typeToConvert == typeof(global::Spotify.ArtistObjectType)

                    || typeToConvert == typeof(global::Spotify.ArtistObjectType?)

                    || typeToConvert == typeof(global::Spotify.SimplifiedArtistObjectType)

                    || typeToConvert == typeof(global::Spotify.SimplifiedArtistObjectType?)

                    || typeToConvert == typeof(global::Spotify.PlaylistUserObjectType)

                    || typeToConvert == typeof(global::Spotify.PlaylistUserObjectType?)

                    || typeToConvert == typeof(global::Spotify.TrackBaseType)

                    || typeToConvert == typeof(global::Spotify.TrackBaseType?)

                    || typeToConvert == typeof(global::Spotify.EpisodeBaseVariant2Type)

                    || typeToConvert == typeof(global::Spotify.EpisodeBaseVariant2Type?)

                    || typeToConvert == typeof(global::Spotify.EpisodeFieldsReleaseDatePrecision)

                    || typeToConvert == typeof(global::Spotify.EpisodeFieldsReleaseDatePrecision?)

                    || typeToConvert == typeof(global::Spotify.ShowBaseType)

                    || typeToConvert == typeof(global::Spotify.ShowBaseType?)

                    || typeToConvert == typeof(global::Spotify.AudiobookBaseType)

                    || typeToConvert == typeof(global::Spotify.AudiobookBaseType?)

                    || typeToConvert == typeof(global::Spotify.AlbumBaseAlbumType)

                    || typeToConvert == typeof(global::Spotify.AlbumBaseAlbumType?)

                    || typeToConvert == typeof(global::Spotify.AlbumBaseReleaseDatePrecision)

                    || typeToConvert == typeof(global::Spotify.AlbumBaseReleaseDatePrecision?)

                    || typeToConvert == typeof(global::Spotify.AlbumBaseType)

                    || typeToConvert == typeof(global::Spotify.AlbumBaseType?)

                    || typeToConvert == typeof(global::Spotify.SearchTypeItem)

                    || typeToConvert == typeof(global::Spotify.SearchTypeItem?)

                    || typeToConvert == typeof(global::Spotify.SearchIncludeExternal)

                    || typeToConvert == typeof(global::Spotify.SearchIncludeExternal?)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType?)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType2)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType2?)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType3)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType3?)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType4)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType4?)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType5)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType5?)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType6)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType6?)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType7)

                    || typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType7?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Spotify.AlbumRestrictionObjectReason))
                {
                    return new global::Spotify.JsonConverters.AlbumRestrictionObjectReasonJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AlbumRestrictionObjectReason?))
                {
                    return new global::Spotify.JsonConverters.AlbumRestrictionObjectReasonNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.ArtistObjectType))
                {
                    return new global::Spotify.JsonConverters.ArtistObjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.ArtistObjectType?))
                {
                    return new global::Spotify.JsonConverters.ArtistObjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SimplifiedArtistObjectType))
                {
                    return new global::Spotify.JsonConverters.SimplifiedArtistObjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SimplifiedArtistObjectType?))
                {
                    return new global::Spotify.JsonConverters.SimplifiedArtistObjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.PlaylistUserObjectType))
                {
                    return new global::Spotify.JsonConverters.PlaylistUserObjectTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.PlaylistUserObjectType?))
                {
                    return new global::Spotify.JsonConverters.PlaylistUserObjectTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.TrackBaseType))
                {
                    return new global::Spotify.JsonConverters.TrackBaseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.TrackBaseType?))
                {
                    return new global::Spotify.JsonConverters.TrackBaseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.EpisodeBaseVariant2Type))
                {
                    return new global::Spotify.JsonConverters.EpisodeBaseVariant2TypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.EpisodeBaseVariant2Type?))
                {
                    return new global::Spotify.JsonConverters.EpisodeBaseVariant2TypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.EpisodeFieldsReleaseDatePrecision))
                {
                    return new global::Spotify.JsonConverters.EpisodeFieldsReleaseDatePrecisionJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.EpisodeFieldsReleaseDatePrecision?))
                {
                    return new global::Spotify.JsonConverters.EpisodeFieldsReleaseDatePrecisionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.ShowBaseType))
                {
                    return new global::Spotify.JsonConverters.ShowBaseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.ShowBaseType?))
                {
                    return new global::Spotify.JsonConverters.ShowBaseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AudiobookBaseType))
                {
                    return new global::Spotify.JsonConverters.AudiobookBaseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AudiobookBaseType?))
                {
                    return new global::Spotify.JsonConverters.AudiobookBaseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AlbumBaseAlbumType))
                {
                    return new global::Spotify.JsonConverters.AlbumBaseAlbumTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AlbumBaseAlbumType?))
                {
                    return new global::Spotify.JsonConverters.AlbumBaseAlbumTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AlbumBaseReleaseDatePrecision))
                {
                    return new global::Spotify.JsonConverters.AlbumBaseReleaseDatePrecisionJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AlbumBaseReleaseDatePrecision?))
                {
                    return new global::Spotify.JsonConverters.AlbumBaseReleaseDatePrecisionNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AlbumBaseType))
                {
                    return new global::Spotify.JsonConverters.AlbumBaseTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.AlbumBaseType?))
                {
                    return new global::Spotify.JsonConverters.AlbumBaseTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchTypeItem))
                {
                    return new global::Spotify.JsonConverters.SearchTypeItemJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchTypeItem?))
                {
                    return new global::Spotify.JsonConverters.SearchTypeItemNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchIncludeExternal))
                {
                    return new global::Spotify.JsonConverters.SearchIncludeExternalJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchIncludeExternal?))
                {
                    return new global::Spotify.JsonConverters.SearchIncludeExternalNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemTypeJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType?))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemTypeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType2))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType2JsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType2?))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType2NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType3))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType3JsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType3?))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType3NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType4))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType4JsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType4?))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType4NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType5))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType5JsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType5?))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType5NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType6))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType6JsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType6?))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType6NullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType7))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType7JsonConverter();
                }

                if (typeToConvert == typeof(global::Spotify.SearchResponseBestMatchItemType7?))
                {
                    return new global::Spotify.JsonConverters.SearchResponseBestMatchItemType7NullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new SearchSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}