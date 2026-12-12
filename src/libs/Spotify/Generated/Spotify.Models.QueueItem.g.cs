#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct QueueItem : global::System.IEquatable<QueueItem>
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
        public global::Spotify.EpisodeObject? EpisodeObject { get; init; }
#else
        public global::Spotify.EpisodeObject? EpisodeObject { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EpisodeObject))]
#endif
        public bool IsEpisodeObject => EpisodeObject != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEpisodeObject(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.EpisodeObject? value)
        {
            value = EpisodeObject;
            return IsEpisodeObject;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeObject PickEpisodeObject() => EpisodeObject is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EpisodeObject' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator QueueItem(global::Spotify.TrackObject value) => new QueueItem((global::Spotify.TrackObject?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.TrackObject?(QueueItem @this) => @this.TrackObject;

        /// <summary>
        ///
        /// </summary>
        public QueueItem(global::Spotify.TrackObject? value)
        {
            TrackObject = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static QueueItem FromTrackObject(global::Spotify.TrackObject? value) => new QueueItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator QueueItem(global::Spotify.EpisodeObject value) => new QueueItem((global::Spotify.EpisodeObject?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.EpisodeObject?(QueueItem @this) => @this.EpisodeObject;

        /// <summary>
        ///
        /// </summary>
        public QueueItem(global::Spotify.EpisodeObject? value)
        {
            EpisodeObject = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static QueueItem FromEpisodeObject(global::Spotify.EpisodeObject? value) => new QueueItem(value);

        /// <summary>
        ///
        /// </summary>
        public QueueItem(
            global::Spotify.TrackObject? trackObject,
            global::Spotify.EpisodeObject? episodeObject
            )
        {
            TrackObject = trackObject;
            EpisodeObject = episodeObject;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            EpisodeObject as object ??
            TrackObject as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TrackObject?.ToString() ??
            EpisodeObject?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTrackObject && !IsEpisodeObject || !IsTrackObject && IsEpisodeObject;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.TrackObject?, TResult>? trackObject = null,
            global::System.Func<global::Spotify.EpisodeObject?, TResult>? episodeObject = null,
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
            else if (EpisodeObject is { } __value1 && episodeObject != null)
            {
                return episodeObject(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.TrackObject?>? trackObject = null,

            global::System.Action<global::Spotify.EpisodeObject?>? episodeObject = null,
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
            else if (EpisodeObject is { } __value1)
            {
                episodeObject?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.TrackObject?>? trackObject = null,
            global::System.Action<global::Spotify.EpisodeObject?>? episodeObject = null,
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
            else if (EpisodeObject is { } __value1)
            {
                episodeObject?.Invoke(__value1);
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
                EpisodeObject,
                typeof(global::Spotify.EpisodeObject),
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
        public bool Equals(QueueItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.TrackObject?>.Default.Equals(TrackObject, other.TrackObject) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.EpisodeObject?>.Default.Equals(EpisodeObject, other.EpisodeObject)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(QueueItem obj1, QueueItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<QueueItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(QueueItem obj1, QueueItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is QueueItem o && Equals(o);
        }
    }
}
