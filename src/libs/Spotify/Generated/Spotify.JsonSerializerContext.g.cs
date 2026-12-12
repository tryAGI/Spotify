
#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        GenerationMode = global::System.Text.Json.Serialization.JsonSourceGenerationMode.Metadata,
        Converters = new global::System.Type[]
        {
            typeof(global::Spotify.JsonConverters.AlbumRestrictionObjectReasonJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumRestrictionObjectReasonNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.ArtistObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.ArtistObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SimplifiedArtistObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.SimplifiedArtistObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.LocalArtistObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.LocalArtistObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.LocalAlbumObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.LocalAlbumObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.LocalTrackObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.LocalTrackObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.PublicUserObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.PublicUserObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.AudioFeaturesObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.AudioFeaturesObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.PlaylistUserObjectTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.PlaylistUserObjectTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.TrackBaseTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.TrackBaseTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.EpisodeBaseVariant2TypeJsonConverter),

            typeof(global::Spotify.JsonConverters.EpisodeBaseVariant2TypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.ShowEpisodeItemVariant2TypeJsonConverter),

            typeof(global::Spotify.JsonConverters.ShowEpisodeItemVariant2TypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.EpisodeFieldsReleaseDatePrecisionJsonConverter),

            typeof(global::Spotify.JsonConverters.EpisodeFieldsReleaseDatePrecisionNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.ShowBaseTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.ShowBaseTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.AudiobookBaseTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.AudiobookBaseTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumBaseAlbumTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumBaseAlbumTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumBaseReleaseDatePrecisionJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumBaseReleaseDatePrecisionNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumBaseTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumBaseTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.ArtistDiscographyAlbumObjectVariant2AlbumGroupJsonConverter),

            typeof(global::Spotify.JsonConverters.ArtistDiscographyAlbumObjectVariant2AlbumGroupNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.ChapterBaseReleaseDatePrecisionJsonConverter),

            typeof(global::Spotify.JsonConverters.ChapterBaseReleaseDatePrecisionNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.ChapterBaseTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.ChapterBaseTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchTypeItemJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchTypeItemNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchIncludeExternalJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchIncludeExternalNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.GetUsersTopArtistsAndTracksTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.GetUsersTopArtistsAndTracksTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.GetFollowedTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.GetFollowedTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType2JsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType2NullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType3JsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType3NullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType4JsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType4NullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType5JsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType5NullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType6JsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType6NullableJsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType7JsonConverter),

            typeof(global::Spotify.JsonConverters.SearchResponseBestMatchItemType7NullableJsonConverter),

            typeof(global::Spotify.JsonConverters.GetUsersTopArtistsAndTracksResponseItemDiscriminatorTypeJsonConverter),

            typeof(global::Spotify.JsonConverters.GetUsersTopArtistsAndTracksResponseItemDiscriminatorTypeNullableJsonConverter),

            typeof(global::Spotify.JsonConverters.PlaylistCatalogTrackObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.CurrentlyPlayingJsonConverter),

            typeof(global::Spotify.JsonConverters.QueueItemJsonConverter),

            typeof(global::Spotify.JsonConverters.CurrentlyPlayingContextObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.CursorPagingPlayHistoryObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.CursorPagingSimplifiedArtistObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingPlaylistObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingArtistDiscographyAlbumObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSimplifiedAlbumObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSavedAlbumObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSimplifiedTrackObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSavedTrackObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingTrackObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingPlaylistTrackObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSimplifiedShowObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSavedShowObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingShowEpisodesJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSimplifiedEpisodeObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSavedEpisodeObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSimplifiedAudiobookObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingArtistObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PagingSimplifiedChapterObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.PlaylistOwnerObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.TrackObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.EpisodeObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.SimplifiedEpisodeObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.EpisodeBaseJsonConverter),

            typeof(global::Spotify.JsonConverters.ShowEpisodeItemJsonConverter),

            typeof(global::Spotify.JsonConverters.ShowObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.SimplifiedShowObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.AudiobookObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.SimplifiedAudiobookObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.SimplifiedAlbumObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.ArtistDiscographyAlbumObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.ChapterObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.SimplifiedChapterObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.AlbumObjectJsonConverter),

            typeof(global::Spotify.JsonConverters.ItemsItemJsonConverter),

            typeof(global::Spotify.JsonConverters.GetUsersTopArtistsAndTracksResponseItemJsonConverter),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.ContextObject, object>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.PlaylistCatalogTrackObject?, global::Spotify.LocalTrackObject, global::Spotify.EpisodeObject?, object>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.ContextObject, object>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.TrackObject?, global::Spotify.EpisodeObject?, object>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.AlbumObject?, global::Spotify.UnavailableBatchItem>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.ArtistObject, global::Spotify.UnavailableBatchItem>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.SimplifiedShowObject?, global::Spotify.UnavailableBatchItem>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.EpisodeObject?, global::Spotify.UnavailableBatchItem>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.AudiobookObject?, global::Spotify.UnavailableBatchItem>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.ChapterObject?, global::Spotify.UnavailableBatchItem>),

            typeof(global::Spotify.JsonConverters.OneOfJsonConverter<global::Spotify.TrackObject?, global::Spotify.UnavailableBatchItem>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>),

            typeof(global::Spotify.JsonConverters.AllOfJsonConverter<global::Spotify.PagingObject, global::Spotify.GetUsersTopArtistsAndTracksResponse2>),

            typeof(global::Spotify.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.UnavailableBatchItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.LinkedTrackObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ExternalUrlObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackRestrictionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumRestrictionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumRestrictionObjectReason), TypeInfoPropertyName = "AlbumRestrictionObjectReason2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeRestrictionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChapterRestrictionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.ImageObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ImageObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistObjectType), TypeInfoPropertyName = "ArtistObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedArtistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedArtistObjectType), TypeInfoPropertyName = "SimplifiedArtistObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlayHistoryObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackObject), TypeInfoPropertyName = "TrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.ContextObject, object>), TypeInfoPropertyName = "OneOfContextObjectObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ContextObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistCatalogTrackObject), TypeInfoPropertyName = "PlaylistCatalogTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistCatalogTrackObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.LocalArtistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.LocalArtistObjectType), TypeInfoPropertyName = "LocalArtistObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.LocalAlbumObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.LocalArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.LocalAlbumObjectType), TypeInfoPropertyName = "LocalAlbumObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.LocalTrackObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ExternalIdObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.LocalTrackObjectType), TypeInfoPropertyName = "LocalTrackObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistTrackObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistTrackObjectVideoThumbnail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistUserObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.PlaylistCatalogTrackObject?, global::Spotify.LocalTrackObject, global::Spotify.EpisodeObject?, object>), TypeInfoPropertyName = "OneOfPlaylistCatalogTrackObjectLocalTrackObjectEpisodeObjectObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeObject), TypeInfoPropertyName = "EpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.QueueObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CurrentlyPlaying), TypeInfoPropertyName = "CurrentlyPlaying2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.QueueObjectCurrentlyPlayingDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.QueueItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.QueueItem), TypeInfoPropertyName = "QueueItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.QueueObjectQueueItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CurrentlyPlayingContextObject), TypeInfoPropertyName = "CurrentlyPlayingContextObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CurrentlyPlayingItemObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CurrentlyPlayingContextObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.DeviceObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.EpisodeObject?, object>), TypeInfoPropertyName = "OneOfTrackObjectEpisodeObjectObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CurrentlyPlayingItemObjectActions))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.DisallowsObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ErrorObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PrivateUserObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PublicUserObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.FollowersObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PublicUserObjectType), TypeInfoPropertyName = "PublicUserObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudioAnalysisObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudioAnalysisObjectMeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTimeOffset))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudioAnalysisObjectTrack))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(float))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.TimeIntervalObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TimeIntervalObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SectionObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SectionObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SegmentObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SegmentObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudioFeaturesObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudioFeaturesObjectType), TypeInfoPropertyName = "AudioFeaturesObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedTrackObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CursorObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CursorPagingObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CursorPagingPlayHistoryObject), TypeInfoPropertyName = "CursorPagingPlayHistoryObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CursorPagingPlayHistoryObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.PlayHistoryObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CursorPagingSimplifiedArtistObject), TypeInfoPropertyName = "CursorPagingSimplifiedArtistObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CursorPagingSimplifiedArtistObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.ArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingPlaylistObject), TypeInfoPropertyName = "PagingPlaylistObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingPlaylistObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedPlaylistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedPlaylistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingFeaturedPlaylistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingArtistDiscographyAlbumObject), TypeInfoPropertyName = "PagingArtistDiscographyAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingArtistDiscographyAlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.ArtistDiscographyAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistDiscographyAlbumObject), TypeInfoPropertyName = "ArtistDiscographyAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAlbumObject), TypeInfoPropertyName = "PagingSimplifiedAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAlbumObject), TypeInfoPropertyName = "SimplifiedAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedAlbumObject), TypeInfoPropertyName = "PagingSavedAlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedAlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SavedAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SavedAlbumObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedTrackObject), TypeInfoPropertyName = "PagingSimplifiedTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedTrackObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedTrackObject), TypeInfoPropertyName = "PagingSavedTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedTrackObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SavedTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SavedTrackObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingTrackObject), TypeInfoPropertyName = "PagingTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingTrackObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.TrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingPlaylistTrackObject), TypeInfoPropertyName = "PagingPlaylistTrackObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingPlaylistTrackObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.PlaylistTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedShowObject), TypeInfoPropertyName = "PagingSimplifiedShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedShowObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedShowObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedShowObject), TypeInfoPropertyName = "SimplifiedShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedShowObject), TypeInfoPropertyName = "PagingSavedShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedShowObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SavedShowObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SavedShowObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingShowEpisodes), TypeInfoPropertyName = "PagingShowEpisodes2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingShowEpisodesVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.ShowEpisodeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowEpisodeItem), TypeInfoPropertyName = "ShowEpisodeItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedEpisodeObject), TypeInfoPropertyName = "PagingSimplifiedEpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedEpisodeObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedEpisodeObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedEpisodeObject), TypeInfoPropertyName = "SimplifiedEpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedEpisodeObject), TypeInfoPropertyName = "PagingSavedEpisodeObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSavedEpisodeObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SavedEpisodeObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SavedEpisodeObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAudiobookObject), TypeInfoPropertyName = "PagingSimplifiedAudiobookObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedAudiobookObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedAudiobookObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAudiobookObject), TypeInfoPropertyName = "SimplifiedAudiobookObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingArtistObject), TypeInfoPropertyName = "PagingArtistObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingArtistObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedChapterObject), TypeInfoPropertyName = "PagingSimplifiedChapterObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PagingSimplifiedChapterObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SimplifiedChapterObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedChapterObject), TypeInfoPropertyName = "SimplifiedChapterObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RecommendationsObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.RecommendationSeedObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RecommendationSeedObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumObject), TypeInfoPropertyName = "AlbumObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistOwnerObject), TypeInfoPropertyName = "PlaylistOwnerObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistTracksRefObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistUserObjectType), TypeInfoPropertyName = "PlaylistUserObjectType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PlaylistOwnerObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CategoryObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackBaseType), TypeInfoPropertyName = "TrackBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TrackObjectVariant1))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBase), TypeInfoPropertyName = "EpisodeBase2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeFields))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBaseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeBaseVariant2Type), TypeInfoPropertyName = "EpisodeBaseVariant2Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowEpisodeItemVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowEpisodeItemVariant2Type), TypeInfoPropertyName = "ShowEpisodeItemVariant2Type2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.EpisodeFieldsReleaseDatePrecision), TypeInfoPropertyName = "EpisodeFieldsReleaseDatePrecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ResumePointObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.CopyrightObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CopyrightObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowBaseType), TypeInfoPropertyName = "ShowBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowObject), TypeInfoPropertyName = "ShowObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ShowObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudiobookBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.AuthorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AuthorObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.NarratorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.NarratorObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudiobookBaseType), TypeInfoPropertyName = "AudiobookBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudiobookObject), TypeInfoPropertyName = "AudiobookObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AudiobookObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseAlbumType), TypeInfoPropertyName = "AlbumBaseAlbumType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseReleaseDatePrecision), TypeInfoPropertyName = "AlbumBaseReleaseDatePrecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumBaseType), TypeInfoPropertyName = "AlbumBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SimplifiedAlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistDiscographyAlbumObjectVariant2))]
    #pragma warning disable CS0618 // This registration names a deprecated API model.
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ArtistDiscographyAlbumObjectVariant2AlbumGroup), TypeInfoPropertyName = "ArtistDiscographyAlbumObjectVariant2AlbumGroup2")]
    #pragma warning restore CS0618
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChapterObject), TypeInfoPropertyName = "ChapterObject2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChapterBase))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChapterObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChapterBaseReleaseDatePrecision), TypeInfoPropertyName = "ChapterBaseReleaseDatePrecision2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChapterBaseType), TypeInfoPropertyName = "ChapterBaseType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AlbumObjectVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ExplicitContentSettingsObject))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChangePlaylistDetailsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AddItemsToPlaylistRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ReorderOrReplacePlaylistsItemsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RemoveItemsPlaylistRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.RemoveItemsPlaylistRequestItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RemoveItemsPlaylistRequestItem))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CreatePlaylistRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TransferAUsersPlaybackRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.StartAUsersPlaybackRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.SearchTypeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchTypeItem), TypeInfoPropertyName = "SearchTypeItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SearchIncludeExternal), TypeInfoPropertyName = "SearchIncludeExternal2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksType), TypeInfoPropertyName = "GetUsersTopArtistsAndTracksType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetFollowedType), TypeInfoPropertyName = "GetFollowedType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAlbumsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.AlbumObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.AlbumObject?, global::Spotify.UnavailableBatchItem>), TypeInfoPropertyName = "OneOfAlbumObjectUnavailableBatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAlbumsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAlbumsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAlbumsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAlbumsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAnAlbumResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAnAlbumsTracksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleArtistsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.ArtistObject, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.ArtistObject, global::Spotify.UnavailableBatchItem>), TypeInfoPropertyName = "OneOfArtistObjectUnavailableBatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleArtistsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleArtistsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleArtistsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleArtistsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAnArtistResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAnArtistsAlbumsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleShowsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.SimplifiedShowObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.SimplifiedShowObject?, global::Spotify.UnavailableBatchItem>), TypeInfoPropertyName = "OneOfSimplifiedShowObjectUnavailableBatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleShowsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleShowsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleShowsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleShowsResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAShowResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAShowsEpisodesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleEpisodesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.EpisodeObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.EpisodeObject?, global::Spotify.UnavailableBatchItem>), TypeInfoPropertyName = "OneOfEpisodeObjectUnavailableBatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleEpisodesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleEpisodesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleEpisodesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleEpisodesResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAnEpisodeResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAudiobooksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.AudiobookObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.AudiobookObject?, global::Spotify.UnavailableBatchItem>), TypeInfoPropertyName = "OneOfAudiobookObjectUnavailableBatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAudiobooksResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAudiobooksResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAudiobooksResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetMultipleAudiobooksResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAnAudiobookResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAudiobookChaptersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersSavedAudiobooksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralChaptersResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.ChapterObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.ChapterObject?, global::Spotify.UnavailableBatchItem>), TypeInfoPropertyName = "OneOfChapterObjectUnavailableBatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralChaptersResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralChaptersResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralChaptersResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralChaptersResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAChapterResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralTracksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.UnavailableBatchItem>), TypeInfoPropertyName = "OneOfTrackObjectUnavailableBatchItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralTracksResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralTracksResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralTracksResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetSeveralTracksResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetTrackResponse))]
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
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetCurrentUsersProfileResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetPlaylistResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ChangePlaylistDetailsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetPlaylistsItemsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AddItemsToPlaylistResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AddItemsToPlaylistResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AddItemsToPlaylistResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AddItemsToPlaylistResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ReorderOrReplacePlaylistsItemsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ReorderOrReplacePlaylistsItemsResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ReorderOrReplacePlaylistsItemsResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ReorderOrReplacePlaylistsItemsResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RemoveItemsPlaylistResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RemoveItemsPlaylistResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RemoveItemsPlaylistResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RemoveItemsPlaylistResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAListOfCurrentUsersPlaylistsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CreatePlaylistResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SaveLibraryItemsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.RemoveLibraryItemsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<bool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.CheckLibraryContainsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersSavedAlbumsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersSavedTracksResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersSavedEpisodesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersSavedShowsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AllOf<global::Spotify.PagingObject, global::Spotify.GetUsersTopArtistsAndTracksResponse2>), TypeInfoPropertyName = "AllOfPagingObjectGetUsersTopArtistsAndTracksResponse22")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.GetUsersTopArtistsAndTracksResponseItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksResponseItem), TypeInfoPropertyName = "GetUsersTopArtistsAndTracksResponseItem2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksResponseItemDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksResponseItemDiscriminatorType), TypeInfoPropertyName = "GetUsersTopArtistsAndTracksResponseItemDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetUsersTopArtistsAndTracksResponse5))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetPlaylistCoverResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.UploadCustomPlaylistCoverResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetFollowedResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetFollowedResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetFollowedResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetFollowedResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetInformationAboutTheUsersCurrentPlaybackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.TransferAUsersPlaybackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAUsersAvailableDevicesResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Spotify.DeviceObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAUsersAvailableDevicesResponse2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAUsersAvailableDevicesResponse3))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetAUsersAvailableDevicesResponse4))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetTheUsersCurrentlyPlayingTrackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.StartAUsersPlaybackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.PauseAUsersPlaybackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SkipUsersPlaybackToNextTrackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SkipUsersPlaybackToPreviousTrackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SeekToPositionInCurrentlyPlayingTrackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SetRepeatModeOnUsersPlaybackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.SetVolumeForUsersPlaybackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.ToggleShuffleForUsersPlaybackResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetRecentlyPlayedResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.GetQueueResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Spotify.AddToQueueResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ImageObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.LocalArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.QueueItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.TimeIntervalObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SectionObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SegmentObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<double>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.PlayHistoryObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ArtistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedPlaylistObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ArtistDiscographyAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SavedAlbumObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SavedTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.TrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.PlaylistTrackObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedShowObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SavedShowObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ShowEpisodeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedEpisodeObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SavedEpisodeObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedAudiobookObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SimplifiedChapterObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.RecommendationSeedObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.CopyrightObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.AuthorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.NarratorObject>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.RemoveItemsPlaylistRequestItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.SearchTypeItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.AlbumObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.ArtistObject, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.SimplifiedShowObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.EpisodeObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.AudiobookObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.ChapterObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.UnavailableBatchItem>>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.ItemsItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<bool>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.GetUsersTopArtistsAndTracksResponseItem>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Spotify.DeviceObject>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}