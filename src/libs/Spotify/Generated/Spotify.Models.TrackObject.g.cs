#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct TrackObject : global::System.IEquatable<TrackObject>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.TrackObjectVariant1? TrackObjectVariant1 { get; init; }
#else
        public global::Spotify.TrackObjectVariant1? TrackObjectVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(TrackObjectVariant1))]
#endif
        public bool IsTrackObjectVariant1 => TrackObjectVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickTrackObjectVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.TrackObjectVariant1? value)
        {
            value = TrackObjectVariant1;
            return IsTrackObjectVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackObjectVariant1 PickTrackObjectVariant1() => TrackObjectVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'TrackObjectVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.TrackBase? Base { get; init; }
#else
        public global::Spotify.TrackBase? Base { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Base))]
#endif
        public bool IsBase => Base != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.TrackBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.TrackBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TrackObject(global::Spotify.TrackObjectVariant1 value) => new TrackObject((global::Spotify.TrackObjectVariant1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.TrackObjectVariant1?(TrackObject @this) => @this.TrackObjectVariant1;

        /// <summary>
        ///
        /// </summary>
        public TrackObject(global::Spotify.TrackObjectVariant1? value)
        {
            TrackObjectVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TrackObject FromTrackObjectVariant1(global::Spotify.TrackObjectVariant1? value) => new TrackObject(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TrackObject(global::Spotify.TrackBase value) => new TrackObject((global::Spotify.TrackBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.TrackBase?(TrackObject @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public TrackObject(global::Spotify.TrackBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TrackObject FromBase(global::Spotify.TrackBase? value) => new TrackObject(value);

        /// <summary>
        ///
        /// </summary>
        public TrackObject(
            global::Spotify.TrackObjectVariant1? trackObjectVariant1,
            global::Spotify.TrackBase? @base
            )
        {
            TrackObjectVariant1 = trackObjectVariant1;
            Base = @base;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Base as object ??
            TrackObjectVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            TrackObjectVariant1?.ToString() ??
            Base?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsTrackObjectVariant1 && IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.TrackObjectVariant1, TResult>? trackObjectVariant1 = null,
            global::System.Func<global::Spotify.TrackBase, TResult>? @base = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackObjectVariant1 is { } __value0 && trackObjectVariant1 != null)
            {
                return trackObjectVariant1(__value0);
            }
            else if (Base is { } __value1 && @base != null)
            {
                return @base(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.TrackObjectVariant1>? trackObjectVariant1 = null,

            global::System.Action<global::Spotify.TrackBase>? @base = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackObjectVariant1 is { } __value0)
            {
                trackObjectVariant1?.Invoke(__value0);
            }
            else if (Base is { } __value1)
            {
                @base?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.TrackObjectVariant1>? trackObjectVariant1 = null,
            global::System.Action<global::Spotify.TrackBase>? @base = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (TrackObjectVariant1 is { } __value0)
            {
                trackObjectVariant1?.Invoke(__value0);
            }
            else if (Base is { } __value1)
            {
                @base?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                TrackObjectVariant1,
                typeof(global::Spotify.TrackObjectVariant1),
                Base,
                typeof(global::Spotify.TrackBase),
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
        public bool Equals(TrackObject other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.TrackObjectVariant1?>.Default.Equals(TrackObjectVariant1, other.TrackObjectVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.TrackBase?>.Default.Equals(Base, other.Base)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TrackObject obj1, TrackObject obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TrackObject>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TrackObject obj1, TrackObject obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TrackObject o && Equals(o);
        }
    }
}
