#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PlaylistCatalogTrackObject : global::System.IEquatable<PlaylistCatalogTrackObject>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.TrackObject? TrackObject { get; init; }
#else
        public global::Spotify.TrackObject? TrackObject { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrackObject))]
#endif
        public bool IsTrackObject => TrackObject != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrackObject(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.TrackObject? value)
        {
            value = TrackObject;
            return IsTrackObject;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackObject PickTrackObject() => TrackObject is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrackObject' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.PlaylistCatalogTrackObjectVariant2? PlaylistCatalogTrackObjectVariant2 { get; init; }
#else
        public global::Spotify.PlaylistCatalogTrackObjectVariant2? PlaylistCatalogTrackObjectVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PlaylistCatalogTrackObjectVariant2))]
#endif
        public bool IsPlaylistCatalogTrackObjectVariant2 => PlaylistCatalogTrackObjectVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPlaylistCatalogTrackObjectVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.PlaylistCatalogTrackObjectVariant2? value)
        {
            value = PlaylistCatalogTrackObjectVariant2;
            return IsPlaylistCatalogTrackObjectVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PlaylistCatalogTrackObjectVariant2 PickPlaylistCatalogTrackObjectVariant2() => PlaylistCatalogTrackObjectVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PlaylistCatalogTrackObjectVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PlaylistCatalogTrackObject(global::Spotify.TrackObject value) => new PlaylistCatalogTrackObject((global::Spotify.TrackObject?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.TrackObject?(PlaylistCatalogTrackObject @this) => @this.TrackObject;

        /// <summary>
        ///
        /// </summary>
        public PlaylistCatalogTrackObject(global::Spotify.TrackObject? value)
        {
            TrackObject = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PlaylistCatalogTrackObject FromTrackObject(global::Spotify.TrackObject? value) => new PlaylistCatalogTrackObject(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PlaylistCatalogTrackObject(global::Spotify.PlaylistCatalogTrackObjectVariant2 value) => new PlaylistCatalogTrackObject((global::Spotify.PlaylistCatalogTrackObjectVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.PlaylistCatalogTrackObjectVariant2?(PlaylistCatalogTrackObject @this) => @this.PlaylistCatalogTrackObjectVariant2;

        /// <summary>
        ///
        /// </summary>
        public PlaylistCatalogTrackObject(global::Spotify.PlaylistCatalogTrackObjectVariant2? value)
        {
            PlaylistCatalogTrackObjectVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PlaylistCatalogTrackObject FromPlaylistCatalogTrackObjectVariant2(global::Spotify.PlaylistCatalogTrackObjectVariant2? value) => new PlaylistCatalogTrackObject(value);

        /// <summary>
        ///
        /// </summary>
        public PlaylistCatalogTrackObject(
            global::Spotify.TrackObject? trackObject,
            global::Spotify.PlaylistCatalogTrackObjectVariant2? playlistCatalogTrackObjectVariant2
            )
        {
            TrackObject = trackObject;
            PlaylistCatalogTrackObjectVariant2 = playlistCatalogTrackObjectVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            PlaylistCatalogTrackObjectVariant2 as object ??
            TrackObject as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TrackObject?.ToString() ??
            PlaylistCatalogTrackObjectVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTrackObject && IsPlaylistCatalogTrackObjectVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.TrackObject?, TResult>? trackObject = null,
            global::System.Func<global::Spotify.PlaylistCatalogTrackObjectVariant2, TResult>? playlistCatalogTrackObjectVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackObject is { } __value0 && trackObject != null)
            {
                return trackObject(__value0);
            }
            else if (PlaylistCatalogTrackObjectVariant2 is { } __value1 && playlistCatalogTrackObjectVariant2 != null)
            {
                return playlistCatalogTrackObjectVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.TrackObject?>? trackObject = null,

            global::System.Action<global::Spotify.PlaylistCatalogTrackObjectVariant2>? playlistCatalogTrackObjectVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackObject is { } __value0)
            {
                trackObject?.Invoke(__value0);
            }
            else if (PlaylistCatalogTrackObjectVariant2 is { } __value1)
            {
                playlistCatalogTrackObjectVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.TrackObject?>? trackObject = null,
            global::System.Action<global::Spotify.PlaylistCatalogTrackObjectVariant2>? playlistCatalogTrackObjectVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackObject is { } __value0)
            {
                trackObject?.Invoke(__value0);
            }
            else if (PlaylistCatalogTrackObjectVariant2 is { } __value1)
            {
                playlistCatalogTrackObjectVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TrackObject,
                typeof(global::Spotify.TrackObject),
                PlaylistCatalogTrackObjectVariant2,
                typeof(global::Spotify.PlaylistCatalogTrackObjectVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(PlaylistCatalogTrackObject other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.TrackObject?>.Default.Equals(TrackObject, other.TrackObject) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.PlaylistCatalogTrackObjectVariant2?>.Default.Equals(PlaylistCatalogTrackObjectVariant2, other.PlaylistCatalogTrackObjectVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PlaylistCatalogTrackObject obj1, PlaylistCatalogTrackObject obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PlaylistCatalogTrackObject>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PlaylistCatalogTrackObject obj1, PlaylistCatalogTrackObject obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PlaylistCatalogTrackObject o && Equals(o);
        }
    }
}
