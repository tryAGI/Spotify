
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.UnavailableBatchItem? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.LinkedTrackObject? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ExternalUrlObject? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackRestrictionObject? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumRestrictionObject? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumRestrictionObjectReason? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeRestrictionObject? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChapterRestrictionObject? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ArtistObject? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.ImageObject>? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ImageObject? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ArtistObjectType? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedArtistObject? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedArtistObjectType? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlayHistoryObject? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackObject? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.ContextObject, object>? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ContextObject? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistCatalogTrackObject? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistCatalogTrackObjectVariant2? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.LocalArtistObject? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.LocalArtistObjectType? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.LocalAlbumObject? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.LocalArtistObject>? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.LocalAlbumObjectType? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.LocalTrackObject? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ExternalIdObject? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.LocalTrackObjectType? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistTrackObject? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistTrackObjectVideoThumbnail? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistUserObject? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.PlaylistCatalogTrackObject?, global::Spotify.LocalTrackObject, global::Spotify.EpisodeObject?, object>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeObject? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.QueueObject? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CurrentlyPlaying? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.QueueObjectCurrentlyPlayingDiscriminator? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.QueueItem>? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.QueueItem? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.QueueObjectQueueItemDiscriminator? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CurrentlyPlayingContextObject? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CurrentlyPlayingItemObject? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CurrentlyPlayingContextObjectVariant2? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.DeviceObject? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.EpisodeObject?, object>? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CurrentlyPlayingItemObjectActions? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.DisallowsObject? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ErrorObject? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PrivateUserObject? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PublicUserObject? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.FollowersObject? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PublicUserObjectType? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudioAnalysisObject? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudioAnalysisObjectMeta? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTimeOffset? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudioAnalysisObjectTrack? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public float? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.TimeIntervalObject>? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TimeIntervalObject? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SectionObject>? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SectionObject? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SegmentObject>? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SegmentObject? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double>? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudioFeaturesObject? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudioFeaturesObjectType? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedTrackObject? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedArtistObject>? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CursorObject? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CursorPagingObject? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CursorPagingPlayHistoryObject? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CursorPagingPlayHistoryObjectVariant2? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.PlayHistoryObject>? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CursorPagingSimplifiedArtistObject? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CursorPagingSimplifiedArtistObjectVariant2? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.ArtistObject>? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingObject? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingPlaylistObject? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingPlaylistObjectVariant2? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedPlaylistObject>? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedPlaylistObject? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingFeaturedPlaylistObject? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingArtistDiscographyAlbumObject? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingArtistDiscographyAlbumObjectVariant2? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.ArtistDiscographyAlbumObject>? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ArtistDiscographyAlbumObject? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedAlbumObject? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedAlbumObjectVariant2? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedAlbumObject>? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedAlbumObject? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedAlbumObject? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedAlbumObjectVariant2? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SavedAlbumObject>? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SavedAlbumObject? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedTrackObject? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedTrackObjectVariant2? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedTrackObject>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedTrackObject? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedTrackObjectVariant2? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SavedTrackObject>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SavedTrackObject? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingTrackObject? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingTrackObjectVariant2? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.TrackObject>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingPlaylistTrackObject? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingPlaylistTrackObjectVariant2? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.PlaylistTrackObject>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedShowObject? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedShowObjectVariant2? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedShowObject>? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedShowObject? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedShowObject? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedShowObjectVariant2? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SavedShowObject>? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SavedShowObject? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingShowEpisodes? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingShowEpisodesVariant2? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.ShowEpisodeItem>? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowEpisodeItem? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedEpisodeObject? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedEpisodeObjectVariant2? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedEpisodeObject>? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedEpisodeObject? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedEpisodeObject? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSavedEpisodeObjectVariant2? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SavedEpisodeObject>? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SavedEpisodeObject? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedAudiobookObject? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedAudiobookObjectVariant2? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedAudiobookObject>? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedAudiobookObject? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingArtistObject? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingArtistObjectVariant2? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedChapterObject? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingSimplifiedChapterObjectVariant2? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SimplifiedChapterObject>? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedChapterObject? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RecommendationsObject? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.RecommendationSeedObject>? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RecommendationSeedObject? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumObject? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistObject? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistOwnerObject? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistTracksRefObject? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistUserObjectType? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistOwnerObjectVariant2? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CategoryObject? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackBase? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackBaseType? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackObjectVariant1? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeBase? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeObjectVariant2? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeFields? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeBaseVariant2? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeBaseVariant2Type? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowEpisodeItemVariant2? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowEpisodeItemVariant2Type? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeFieldsReleaseDatePrecision? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ResumePointObject? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowBase? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.CopyrightObject>? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CopyrightObject? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowBaseType? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowObject? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowObjectVariant2? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudiobookBase? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.AuthorObject>? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AuthorObject? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.NarratorObject>? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.NarratorObject? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudiobookBaseType? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudiobookObject? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AudiobookObjectVariant2? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumBase? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumBaseAlbumType? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumBaseReleaseDatePrecision? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumBaseType? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SimplifiedAlbumObjectVariant2? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ArtistDiscographyAlbumObjectVariant2? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ArtistDiscographyAlbumObjectVariant2AlbumGroup? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChapterObject? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChapterBase? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChapterObjectVariant2? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChapterBaseReleaseDatePrecision? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChapterBaseType? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AlbumObjectVariant2? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ExplicitContentSettingsObject? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChangePlaylistDetailsRequest? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AddItemsToPlaylistRequest? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ReorderOrReplacePlaylistsItemsRequest? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RemoveItemsPlaylistRequest? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.RemoveItemsPlaylistRequestItem>? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RemoveItemsPlaylistRequestItem? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CreatePlaylistRequest? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TransferAUsersPlaybackRequest? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.StartAUsersPlaybackRequest? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.SearchTypeItem>? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchTypeItem? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchIncludeExternal? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksType? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetFollowedType? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAlbumsResponse? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.AlbumObject?, global::Spotify.UnavailableBatchItem>>? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.AlbumObject?, global::Spotify.UnavailableBatchItem>? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAlbumsResponse2? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAlbumsResponse3? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAlbumsResponse4? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAlbumsResponse5? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAnAlbumResponse? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAnAlbumsTracksResponse? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleArtistsResponse? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.ArtistObject, global::Spotify.UnavailableBatchItem>>? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.ArtistObject, global::Spotify.UnavailableBatchItem>? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleArtistsResponse2? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleArtistsResponse3? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleArtistsResponse4? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleArtistsResponse5? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAnArtistResponse? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAnArtistsAlbumsResponse? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleShowsResponse? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.SimplifiedShowObject?, global::Spotify.UnavailableBatchItem>>? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.SimplifiedShowObject?, global::Spotify.UnavailableBatchItem>? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleShowsResponse2? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleShowsResponse3? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleShowsResponse4? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleShowsResponse5? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAShowResponse? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAShowsEpisodesResponse? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleEpisodesResponse? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.EpisodeObject?, global::Spotify.UnavailableBatchItem>>? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.EpisodeObject?, global::Spotify.UnavailableBatchItem>? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleEpisodesResponse2? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleEpisodesResponse3? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleEpisodesResponse4? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleEpisodesResponse5? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAnEpisodeResponse? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAudiobooksResponse? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.AudiobookObject?, global::Spotify.UnavailableBatchItem>>? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.AudiobookObject?, global::Spotify.UnavailableBatchItem>? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAudiobooksResponse2? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAudiobooksResponse3? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAudiobooksResponse4? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetMultipleAudiobooksResponse5? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAnAudiobookResponse? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAudiobookChaptersResponse? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersSavedAudiobooksResponse? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralChaptersResponse? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.ChapterObject?, global::Spotify.UnavailableBatchItem>>? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.ChapterObject?, global::Spotify.UnavailableBatchItem>? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralChaptersResponse2? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralChaptersResponse3? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralChaptersResponse4? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralChaptersResponse5? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAChapterResponse? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralTracksResponse? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.UnavailableBatchItem>>? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.UnavailableBatchItem>? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralTracksResponse2? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralTracksResponse3? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralTracksResponse4? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetSeveralTracksResponse5? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetTrackResponse? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponse? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatch? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.ItemsItem>? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ItemsItem? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItem? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemType? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItem2? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemType2? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItem3? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemType3? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItem4? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemType4? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItem5? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemType5? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItem6? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemType6? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItem7? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemType7? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponseBestMatchItemDiscriminator? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponse2? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponse3? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponse4? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SearchResponse5? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetCurrentUsersProfileResponse? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetPlaylistResponse? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ChangePlaylistDetailsResponse? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetPlaylistsItemsResponse? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AddItemsToPlaylistResponse? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AddItemsToPlaylistResponse2? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AddItemsToPlaylistResponse3? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AddItemsToPlaylistResponse4? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ReorderOrReplacePlaylistsItemsResponse? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ReorderOrReplacePlaylistsItemsResponse2? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ReorderOrReplacePlaylistsItemsResponse3? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ReorderOrReplacePlaylistsItemsResponse4? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RemoveItemsPlaylistResponse? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RemoveItemsPlaylistResponse2? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RemoveItemsPlaylistResponse3? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RemoveItemsPlaylistResponse4? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAListOfCurrentUsersPlaylistsResponse? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CreatePlaylistResponse? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SaveLibraryItemsResponse? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.RemoveLibraryItemsResponse? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<bool>? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CheckLibraryContainsResponse? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersSavedAlbumsResponse? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersSavedTracksResponse? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersSavedEpisodesResponse? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersSavedShowsResponse? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.PagingObject, global::Spotify.GetUsersTopArtistsAndTracksResponse2>? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksResponse2? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.GetUsersTopArtistsAndTracksResponseItem>? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksResponseItem? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksResponseItemDiscriminator? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksResponseItemDiscriminatorType? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksResponse3? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksResponse4? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetUsersTopArtistsAndTracksResponse5? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetPlaylistCoverResponse? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.UploadCustomPlaylistCoverResponse? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetFollowedResponse? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetFollowedResponse2? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetFollowedResponse3? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetFollowedResponse4? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetInformationAboutTheUsersCurrentPlaybackResponse? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TransferAUsersPlaybackResponse? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAUsersAvailableDevicesResponse? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Spotify.DeviceObject>? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAUsersAvailableDevicesResponse2? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAUsersAvailableDevicesResponse3? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetAUsersAvailableDevicesResponse4? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetTheUsersCurrentlyPlayingTrackResponse? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.StartAUsersPlaybackResponse? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PauseAUsersPlaybackResponse? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SkipUsersPlaybackToNextTrackResponse? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SkipUsersPlaybackToPreviousTrackResponse? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SeekToPositionInCurrentlyPlayingTrackResponse? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SetRepeatModeOnUsersPlaybackResponse? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.SetVolumeForUsersPlaybackResponse? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ToggleShuffleForUsersPlaybackResponse? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetRecentlyPlayedResponse? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.GetQueueResponse? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AddToQueueResponse? Type359 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.ImageObject>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.LocalArtistObject>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.QueueItem>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.TimeIntervalObject>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SectionObject>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SegmentObject>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedArtistObject>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.PlayHistoryObject>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.ArtistObject>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedPlaylistObject>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.ArtistDiscographyAlbumObject>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedAlbumObject>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SavedAlbumObject>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedTrackObject>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SavedTrackObject>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.TrackObject>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.PlaylistTrackObject>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedShowObject>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SavedShowObject>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.ShowEpisodeItem>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedEpisodeObject>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SavedEpisodeObject>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedAudiobookObject>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SimplifiedChapterObject>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.RecommendationSeedObject>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.CopyrightObject>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.AuthorObject>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.NarratorObject>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.RemoveItemsPlaylistRequestItem>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.SearchTypeItem>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.AlbumObject?, global::Spotify.UnavailableBatchItem>>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.ArtistObject, global::Spotify.UnavailableBatchItem>>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.SimplifiedShowObject?, global::Spotify.UnavailableBatchItem>>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.EpisodeObject?, global::Spotify.UnavailableBatchItem>>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.AudiobookObject?, global::Spotify.UnavailableBatchItem>>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.ChapterObject?, global::Spotify.UnavailableBatchItem>>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.OneOf<global::Spotify.TrackObject?, global::Spotify.UnavailableBatchItem>>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.ItemsItem>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<bool>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.GetUsersTopArtistsAndTracksResponseItem>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Spotify.DeviceObject>? ListType42 { get; set; }
    }
}