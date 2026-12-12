#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct CurrentlyPlayingContextObject : global::System.IEquatable<CurrentlyPlayingContextObject>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.CurrentlyPlayingItemObject? Item { get; init; }
#else
        public global::Spotify.CurrentlyPlayingItemObject? Item { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Item))]
#endif
        public bool IsItem => Item != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItem(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.CurrentlyPlayingItemObject? value)
        {
            value = Item;
            return IsItem;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CurrentlyPlayingItemObject PickItem() => Item is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Item' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.CurrentlyPlayingContextObjectVariant2? CurrentlyPlayingContextObjectVariant2 { get; init; }
#else
        public global::Spotify.CurrentlyPlayingContextObjectVariant2? CurrentlyPlayingContextObjectVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CurrentlyPlayingContextObjectVariant2))]
#endif
        public bool IsCurrentlyPlayingContextObjectVariant2 => CurrentlyPlayingContextObjectVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCurrentlyPlayingContextObjectVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.CurrentlyPlayingContextObjectVariant2? value)
        {
            value = CurrentlyPlayingContextObjectVariant2;
            return IsCurrentlyPlayingContextObjectVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.CurrentlyPlayingContextObjectVariant2 PickCurrentlyPlayingContextObjectVariant2() => CurrentlyPlayingContextObjectVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CurrentlyPlayingContextObjectVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CurrentlyPlayingContextObject(global::Spotify.CurrentlyPlayingItemObject value) => new CurrentlyPlayingContextObject((global::Spotify.CurrentlyPlayingItemObject?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.CurrentlyPlayingItemObject?(CurrentlyPlayingContextObject @this) => @this.Item;

        /// <summary>
        ///
        /// </summary>
        public CurrentlyPlayingContextObject(global::Spotify.CurrentlyPlayingItemObject? value)
        {
            Item = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CurrentlyPlayingContextObject FromItem(global::Spotify.CurrentlyPlayingItemObject? value) => new CurrentlyPlayingContextObject(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CurrentlyPlayingContextObject(global::Spotify.CurrentlyPlayingContextObjectVariant2 value) => new CurrentlyPlayingContextObject((global::Spotify.CurrentlyPlayingContextObjectVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.CurrentlyPlayingContextObjectVariant2?(CurrentlyPlayingContextObject @this) => @this.CurrentlyPlayingContextObjectVariant2;

        /// <summary>
        ///
        /// </summary>
        public CurrentlyPlayingContextObject(global::Spotify.CurrentlyPlayingContextObjectVariant2? value)
        {
            CurrentlyPlayingContextObjectVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CurrentlyPlayingContextObject FromCurrentlyPlayingContextObjectVariant2(global::Spotify.CurrentlyPlayingContextObjectVariant2? value) => new CurrentlyPlayingContextObject(value);

        /// <summary>
        ///
        /// </summary>
        public CurrentlyPlayingContextObject(
            global::Spotify.CurrentlyPlayingItemObject? item,
            global::Spotify.CurrentlyPlayingContextObjectVariant2? currentlyPlayingContextObjectVariant2
            )
        {
            Item = item;
            CurrentlyPlayingContextObjectVariant2 = currentlyPlayingContextObjectVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CurrentlyPlayingContextObjectVariant2 as object ??
            Item as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Item?.ToString() ??
            CurrentlyPlayingContextObjectVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsItem && IsCurrentlyPlayingContextObjectVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.CurrentlyPlayingItemObject, TResult>? item = null,
            global::System.Func<global::Spotify.CurrentlyPlayingContextObjectVariant2, TResult>? currentlyPlayingContextObjectVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Item is { } __value0 && item != null)
            {
                return item(__value0);
            }
            else if (CurrentlyPlayingContextObjectVariant2 is { } __value1 && currentlyPlayingContextObjectVariant2 != null)
            {
                return currentlyPlayingContextObjectVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.CurrentlyPlayingItemObject>? item = null,

            global::System.Action<global::Spotify.CurrentlyPlayingContextObjectVariant2>? currentlyPlayingContextObjectVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Item is { } __value0)
            {
                item?.Invoke(__value0);
            }
            else if (CurrentlyPlayingContextObjectVariant2 is { } __value1)
            {
                currentlyPlayingContextObjectVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.CurrentlyPlayingItemObject>? item = null,
            global::System.Action<global::Spotify.CurrentlyPlayingContextObjectVariant2>? currentlyPlayingContextObjectVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Item is { } __value0)
            {
                item?.Invoke(__value0);
            }
            else if (CurrentlyPlayingContextObjectVariant2 is { } __value1)
            {
                currentlyPlayingContextObjectVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Item,
                typeof(global::Spotify.CurrentlyPlayingItemObject),
                CurrentlyPlayingContextObjectVariant2,
                typeof(global::Spotify.CurrentlyPlayingContextObjectVariant2),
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
        public bool Equals(CurrentlyPlayingContextObject other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.CurrentlyPlayingItemObject?>.Default.Equals(Item, other.Item) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.CurrentlyPlayingContextObjectVariant2?>.Default.Equals(CurrentlyPlayingContextObjectVariant2, other.CurrentlyPlayingContextObjectVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CurrentlyPlayingContextObject obj1, CurrentlyPlayingContextObject obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CurrentlyPlayingContextObject>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CurrentlyPlayingContextObject obj1, CurrentlyPlayingContextObject obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CurrentlyPlayingContextObject o && Equals(o);
        }
    }
}
