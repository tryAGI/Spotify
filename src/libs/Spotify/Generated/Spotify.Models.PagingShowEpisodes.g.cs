#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct PagingShowEpisodes : global::System.IEquatable<PagingShowEpisodes>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.PagingObject? ObjectValue { get; init; }
#else
        public global::Spotify.PagingObject? ObjectValue { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ObjectValue))]
#endif
        public bool IsObjectValue => ObjectValue != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickObjectValue(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.PagingObject? value)
        {
            value = ObjectValue;
            return IsObjectValue;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingObject PickObjectValue() => ObjectValue is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ObjectValue' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.PagingShowEpisodesVariant2? PagingShowEpisodesVariant2 { get; init; }
#else
        public global::Spotify.PagingShowEpisodesVariant2? PagingShowEpisodesVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PagingShowEpisodesVariant2))]
#endif
        public bool IsPagingShowEpisodesVariant2 => PagingShowEpisodesVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPagingShowEpisodesVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.PagingShowEpisodesVariant2? value)
        {
            value = PagingShowEpisodesVariant2;
            return IsPagingShowEpisodesVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.PagingShowEpisodesVariant2 PickPagingShowEpisodesVariant2() => PagingShowEpisodesVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PagingShowEpisodesVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator PagingShowEpisodes(global::Spotify.PagingObject value) => new PagingShowEpisodes((global::Spotify.PagingObject?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.PagingObject?(PagingShowEpisodes @this) => @this.ObjectValue;

        /// <summary>
        ///
        /// </summary>
        public PagingShowEpisodes(global::Spotify.PagingObject? value)
        {
            ObjectValue = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PagingShowEpisodes FromObjectValue(global::Spotify.PagingObject? value) => new PagingShowEpisodes(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator PagingShowEpisodes(global::Spotify.PagingShowEpisodesVariant2 value) => new PagingShowEpisodes((global::Spotify.PagingShowEpisodesVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.PagingShowEpisodesVariant2?(PagingShowEpisodes @this) => @this.PagingShowEpisodesVariant2;

        /// <summary>
        ///
        /// </summary>
        public PagingShowEpisodes(global::Spotify.PagingShowEpisodesVariant2? value)
        {
            PagingShowEpisodesVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static PagingShowEpisodes FromPagingShowEpisodesVariant2(global::Spotify.PagingShowEpisodesVariant2? value) => new PagingShowEpisodes(value);

        /// <summary>
        ///
        /// </summary>
        public PagingShowEpisodes(
            global::Spotify.PagingObject? objectValue,
            global::Spotify.PagingShowEpisodesVariant2? pagingShowEpisodesVariant2
            )
        {
            ObjectValue = objectValue;
            PagingShowEpisodesVariant2 = pagingShowEpisodesVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            PagingShowEpisodesVariant2 as object ??
            ObjectValue as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ObjectValue?.ToString() ??
            PagingShowEpisodesVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsObjectValue && IsPagingShowEpisodesVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.PagingObject, TResult>? objectValue = null,
            global::System.Func<global::Spotify.PagingShowEpisodesVariant2, TResult>? pagingShowEpisodesVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ObjectValue is { } __value0 && objectValue != null)
            {
                return objectValue(__value0);
            }
            else if (PagingShowEpisodesVariant2 is { } __value1 && pagingShowEpisodesVariant2 != null)
            {
                return pagingShowEpisodesVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.PagingObject>? objectValue = null,

            global::System.Action<global::Spotify.PagingShowEpisodesVariant2>? pagingShowEpisodesVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ObjectValue is { } __value0)
            {
                objectValue?.Invoke(__value0);
            }
            else if (PagingShowEpisodesVariant2 is { } __value1)
            {
                pagingShowEpisodesVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.PagingObject>? objectValue = null,
            global::System.Action<global::Spotify.PagingShowEpisodesVariant2>? pagingShowEpisodesVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ObjectValue is { } __value0)
            {
                objectValue?.Invoke(__value0);
            }
            else if (PagingShowEpisodesVariant2 is { } __value1)
            {
                pagingShowEpisodesVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ObjectValue,
                typeof(global::Spotify.PagingObject),
                PagingShowEpisodesVariant2,
                typeof(global::Spotify.PagingShowEpisodesVariant2),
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
        public bool Equals(PagingShowEpisodes other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.PagingObject?>.Default.Equals(ObjectValue, other.ObjectValue) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.PagingShowEpisodesVariant2?>.Default.Equals(PagingShowEpisodesVariant2, other.PagingShowEpisodesVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(PagingShowEpisodes obj1, PagingShowEpisodes obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<PagingShowEpisodes>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(PagingShowEpisodes obj1, PagingShowEpisodes obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is PagingShowEpisodes o && Equals(o);
        }
    }
}
