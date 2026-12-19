#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct EpisodeBase : global::System.IEquatable<EpisodeBase>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.EpisodeFields? Fields { get; init; }
#else
        public global::Spotify.EpisodeFields? Fields { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Fields))]
#endif
        public bool IsFields => Fields != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFields(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.EpisodeFields? value)
        {
            value = Fields;
            return IsFields;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeFields PickFields() => Fields is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Fields' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.EpisodeBaseVariant2? EpisodeBaseVariant2 { get; init; }
#else
        public global::Spotify.EpisodeBaseVariant2? EpisodeBaseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EpisodeBaseVariant2))]
#endif
        public bool IsEpisodeBaseVariant2 => EpisodeBaseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEpisodeBaseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.EpisodeBaseVariant2? value)
        {
            value = EpisodeBaseVariant2;
            return IsEpisodeBaseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.EpisodeBaseVariant2 PickEpisodeBaseVariant2() => EpisodeBaseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EpisodeBaseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator EpisodeBase(global::Spotify.EpisodeFields value) => new EpisodeBase((global::Spotify.EpisodeFields?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.EpisodeFields?(EpisodeBase @this) => @this.Fields;

        /// <summary>
        ///
        /// </summary>
        public EpisodeBase(global::Spotify.EpisodeFields? value)
        {
            Fields = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EpisodeBase FromFields(global::Spotify.EpisodeFields? value) => new EpisodeBase(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator EpisodeBase(global::Spotify.EpisodeBaseVariant2 value) => new EpisodeBase((global::Spotify.EpisodeBaseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.EpisodeBaseVariant2?(EpisodeBase @this) => @this.EpisodeBaseVariant2;

        /// <summary>
        ///
        /// </summary>
        public EpisodeBase(global::Spotify.EpisodeBaseVariant2? value)
        {
            EpisodeBaseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static EpisodeBase FromEpisodeBaseVariant2(global::Spotify.EpisodeBaseVariant2? value) => new EpisodeBase(value);

        /// <summary>
        ///
        /// </summary>
        public EpisodeBase(
            global::Spotify.EpisodeFields? fields,
            global::Spotify.EpisodeBaseVariant2? episodeBaseVariant2
            )
        {
            Fields = fields;
            EpisodeBaseVariant2 = episodeBaseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            EpisodeBaseVariant2 as object ??
            Fields as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Fields?.ToString() ??
            EpisodeBaseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFields && IsEpisodeBaseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.EpisodeFields, TResult>? fields = null,
            global::System.Func<global::Spotify.EpisodeBaseVariant2, TResult>? episodeBaseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Fields is { } __value0 && fields != null)
            {
                return fields(__value0);
            }
            else if (EpisodeBaseVariant2 is { } __value1 && episodeBaseVariant2 != null)
            {
                return episodeBaseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.EpisodeFields>? fields = null,

            global::System.Action<global::Spotify.EpisodeBaseVariant2>? episodeBaseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Fields is { } __value0)
            {
                fields?.Invoke(__value0);
            }
            else if (EpisodeBaseVariant2 is { } __value1)
            {
                episodeBaseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.EpisodeFields>? fields = null,
            global::System.Action<global::Spotify.EpisodeBaseVariant2>? episodeBaseVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Fields is { } __value0)
            {
                fields?.Invoke(__value0);
            }
            else if (EpisodeBaseVariant2 is { } __value1)
            {
                episodeBaseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Fields,
                typeof(global::Spotify.EpisodeFields),
                EpisodeBaseVariant2,
                typeof(global::Spotify.EpisodeBaseVariant2),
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
        public bool Equals(EpisodeBase other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.EpisodeFields?>.Default.Equals(Fields, other.Fields) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.EpisodeBaseVariant2?>.Default.Equals(EpisodeBaseVariant2, other.EpisodeBaseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(EpisodeBase obj1, EpisodeBase obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<EpisodeBase>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(EpisodeBase obj1, EpisodeBase obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is EpisodeBase o && Equals(o);
        }
    }
}
