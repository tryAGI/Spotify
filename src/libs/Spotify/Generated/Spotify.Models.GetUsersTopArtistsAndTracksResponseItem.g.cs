#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct GetUsersTopArtistsAndTracksResponseItem : global::System.IEquatable<GetUsersTopArtistsAndTracksResponseItem>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.ArtistObject? Artist { get; init; }
#else
        public global::Spotify.ArtistObject? Artist { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Artist))]
#endif
        public bool IsArtist => Artist != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickArtist(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.ArtistObject? value)
        {
            value = Artist;
            return IsArtist;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ArtistObject PickArtist() => Artist is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Artist' but the value was {ToString()}.");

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
        public static implicit operator GetUsersTopArtistsAndTracksResponseItem(global::Spotify.ArtistObject value) => new GetUsersTopArtistsAndTracksResponseItem((global::Spotify.ArtistObject?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.ArtistObject?(GetUsersTopArtistsAndTracksResponseItem @this) => @this.Artist;

        /// <summary>
        ///
        /// </summary>
        public GetUsersTopArtistsAndTracksResponseItem(global::Spotify.ArtistObject? value)
        {
            Artist = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GetUsersTopArtistsAndTracksResponseItem FromArtist(global::Spotify.ArtistObject? value) => new GetUsersTopArtistsAndTracksResponseItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator GetUsersTopArtistsAndTracksResponseItem(global::Spotify.TrackObject value) => new GetUsersTopArtistsAndTracksResponseItem((global::Spotify.TrackObject?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.TrackObject?(GetUsersTopArtistsAndTracksResponseItem @this) => @this.TrackObject;

        /// <summary>
        ///
        /// </summary>
        public GetUsersTopArtistsAndTracksResponseItem(global::Spotify.TrackObject? value)
        {
            TrackObject = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GetUsersTopArtistsAndTracksResponseItem FromTrackObject(global::Spotify.TrackObject? value) => new GetUsersTopArtistsAndTracksResponseItem(value);

        /// <summary>
        ///
        /// </summary>
        public GetUsersTopArtistsAndTracksResponseItem(
            global::Spotify.ArtistObject? artist,
            global::Spotify.TrackObject? trackObject
            )
        {
            Artist = artist;
            TrackObject = trackObject;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            TrackObject as object ??
            Artist as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Artist?.ToString() ??
            TrackObject?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsArtist && !IsTrackObject || !IsArtist && IsTrackObject;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.ArtistObject, TResult>? artist = null,
            global::System.Func<global::Spotify.TrackObject?, TResult>? trackObject = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Artist is { } __value0 && artist != null)
            {
                return artist(__value0);
            }
            else if (TrackObject is { } __value1 && trackObject != null)
            {
                return trackObject(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.ArtistObject>? artist = null,

            global::System.Action<global::Spotify.TrackObject?>? trackObject = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Artist is { } __value0)
            {
                artist?.Invoke(__value0);
            }
            else if (TrackObject is { } __value1)
            {
                trackObject?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.ArtistObject>? artist = null,
            global::System.Action<global::Spotify.TrackObject?>? trackObject = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Artist is { } __value0)
            {
                artist?.Invoke(__value0);
            }
            else if (TrackObject is { } __value1)
            {
                trackObject?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Artist,
                typeof(global::Spotify.ArtistObject),
                TrackObject,
                typeof(global::Spotify.TrackObject),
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
        public bool Equals(GetUsersTopArtistsAndTracksResponseItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.ArtistObject?>.Default.Equals(Artist, other.Artist) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.TrackObject?>.Default.Equals(TrackObject, other.TrackObject)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(GetUsersTopArtistsAndTracksResponseItem obj1, GetUsersTopArtistsAndTracksResponseItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<GetUsersTopArtistsAndTracksResponseItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GetUsersTopArtistsAndTracksResponseItem obj1, GetUsersTopArtistsAndTracksResponseItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GetUsersTopArtistsAndTracksResponseItem o && Equals(o);
        }
    }
}
