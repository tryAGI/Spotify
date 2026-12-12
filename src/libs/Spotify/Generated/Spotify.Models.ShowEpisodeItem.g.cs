#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ShowEpisodeItem : global::System.IEquatable<ShowEpisodeItem>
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
        public global::Spotify.ShowEpisodeItemVariant2? ShowEpisodeItemVariant2 { get; init; }
#else
        public global::Spotify.ShowEpisodeItemVariant2? ShowEpisodeItemVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ShowEpisodeItemVariant2))]
#endif
        public bool IsShowEpisodeItemVariant2 => ShowEpisodeItemVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickShowEpisodeItemVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.ShowEpisodeItemVariant2? value)
        {
            value = ShowEpisodeItemVariant2;
            return IsShowEpisodeItemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.ShowEpisodeItemVariant2 PickShowEpisodeItemVariant2() => ShowEpisodeItemVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ShowEpisodeItemVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ShowEpisodeItem(global::Spotify.EpisodeFields value) => new ShowEpisodeItem((global::Spotify.EpisodeFields?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.EpisodeFields?(ShowEpisodeItem @this) => @this.Fields;

        /// <summary>
        ///
        /// </summary>
        public ShowEpisodeItem(global::Spotify.EpisodeFields? value)
        {
            Fields = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ShowEpisodeItem FromFields(global::Spotify.EpisodeFields? value) => new ShowEpisodeItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ShowEpisodeItem(global::Spotify.ShowEpisodeItemVariant2 value) => new ShowEpisodeItem((global::Spotify.ShowEpisodeItemVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.ShowEpisodeItemVariant2?(ShowEpisodeItem @this) => @this.ShowEpisodeItemVariant2;

        /// <summary>
        ///
        /// </summary>
        public ShowEpisodeItem(global::Spotify.ShowEpisodeItemVariant2? value)
        {
            ShowEpisodeItemVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ShowEpisodeItem FromShowEpisodeItemVariant2(global::Spotify.ShowEpisodeItemVariant2? value) => new ShowEpisodeItem(value);

        /// <summary>
        ///
        /// </summary>
        public ShowEpisodeItem(
            global::Spotify.EpisodeFields? fields,
            global::Spotify.ShowEpisodeItemVariant2? showEpisodeItemVariant2
            )
        {
            Fields = fields;
            ShowEpisodeItemVariant2 = showEpisodeItemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ShowEpisodeItemVariant2 as object ??
            Fields as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Fields?.ToString() ??
            ShowEpisodeItemVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsFields && IsShowEpisodeItemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.EpisodeFields, TResult>? fields = null,
            global::System.Func<global::Spotify.ShowEpisodeItemVariant2, TResult>? showEpisodeItemVariant2 = null,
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
            else if (ShowEpisodeItemVariant2 is { } __value1 && showEpisodeItemVariant2 != null)
            {
                return showEpisodeItemVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.EpisodeFields>? fields = null,

            global::System.Action<global::Spotify.ShowEpisodeItemVariant2>? showEpisodeItemVariant2 = null,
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
            else if (ShowEpisodeItemVariant2 is { } __value1)
            {
                showEpisodeItemVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.EpisodeFields>? fields = null,
            global::System.Action<global::Spotify.ShowEpisodeItemVariant2>? showEpisodeItemVariant2 = null,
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
            else if (ShowEpisodeItemVariant2 is { } __value1)
            {
                showEpisodeItemVariant2?.Invoke(__value1);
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
                ShowEpisodeItemVariant2,
                typeof(global::Spotify.ShowEpisodeItemVariant2),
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
        public bool Equals(ShowEpisodeItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.EpisodeFields?>.Default.Equals(Fields, other.Fields) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.ShowEpisodeItemVariant2?>.Default.Equals(ShowEpisodeItemVariant2, other.ShowEpisodeItemVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ShowEpisodeItem obj1, ShowEpisodeItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ShowEpisodeItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ShowEpisodeItem obj1, ShowEpisodeItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ShowEpisodeItem o && Equals(o);
        }
    }
}
