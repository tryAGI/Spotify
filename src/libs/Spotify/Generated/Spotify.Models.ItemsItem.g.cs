#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Spotify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ItemsItem : global::System.IEquatable<ItemsItem>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>? ItemsItemVariant1 { get; init; }
#else
        public global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>? ItemsItemVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ItemsItemVariant1))]
#endif
        public bool IsItemsItemVariant1 => ItemsItemVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItemsItemVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>? value)
        {
            value = ItemsItemVariant1;
            return IsItemsItemVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem> PickItemsItemVariant1() => ItemsItemVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ItemsItemVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>? ItemsItemVariant2 { get; init; }
#else
        public global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>? ItemsItemVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ItemsItemVariant2))]
#endif
        public bool IsItemsItemVariant2 => ItemsItemVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItemsItemVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>? value)
        {
            value = ItemsItemVariant2;
            return IsItemsItemVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2> PickItemsItemVariant2() => ItemsItemVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ItemsItemVariant2' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>? ItemsItemVariant3 { get; init; }
#else
        public global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>? ItemsItemVariant3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ItemsItemVariant3))]
#endif
        public bool IsItemsItemVariant3 => ItemsItemVariant3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItemsItemVariant3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>? value)
        {
            value = ItemsItemVariant3;
            return IsItemsItemVariant3;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3> PickItemsItemVariant3() => ItemsItemVariant3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ItemsItemVariant3' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>? ItemsItemVariant4 { get; init; }
#else
        public global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>? ItemsItemVariant4 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ItemsItemVariant4))]
#endif
        public bool IsItemsItemVariant4 => ItemsItemVariant4 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItemsItemVariant4(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>? value)
        {
            value = ItemsItemVariant4;
            return IsItemsItemVariant4;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4> PickItemsItemVariant4() => ItemsItemVariant4 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ItemsItemVariant4' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>? ItemsItemVariant5 { get; init; }
#else
        public global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>? ItemsItemVariant5 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ItemsItemVariant5))]
#endif
        public bool IsItemsItemVariant5 => ItemsItemVariant5 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItemsItemVariant5(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>? value)
        {
            value = ItemsItemVariant5;
            return IsItemsItemVariant5;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5> PickItemsItemVariant5() => ItemsItemVariant5 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ItemsItemVariant5' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>? ItemsItemVariant6 { get; init; }
#else
        public global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>? ItemsItemVariant6 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ItemsItemVariant6))]
#endif
        public bool IsItemsItemVariant6 => ItemsItemVariant6 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItemsItemVariant6(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>? value)
        {
            value = ItemsItemVariant6;
            return IsItemsItemVariant6;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6> PickItemsItemVariant6() => ItemsItemVariant6 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ItemsItemVariant6' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>? ItemsItemVariant7 { get; init; }
#else
        public global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>? ItemsItemVariant7 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ItemsItemVariant7))]
#endif
        public bool IsItemsItemVariant7 => ItemsItemVariant7 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickItemsItemVariant7(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>? value)
        {
            value = ItemsItemVariant7;
            return IsItemsItemVariant7;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7> PickItemsItemVariant7() => ItemsItemVariant7 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ItemsItemVariant7' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemsItem(global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem> value) => new ItemsItem((global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>?(ItemsItem @this) => @this.ItemsItemVariant1;

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>? value)
        {
            ItemsItemVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemsItem FromItemsItemVariant1(global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>? value) => new ItemsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemsItem(global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2> value) => new ItemsItem((global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>?(ItemsItem @this) => @this.ItemsItemVariant2;

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>? value)
        {
            ItemsItemVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemsItem FromItemsItemVariant2(global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>? value) => new ItemsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemsItem(global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3> value) => new ItemsItem((global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>?(ItemsItem @this) => @this.ItemsItemVariant3;

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>? value)
        {
            ItemsItemVariant3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemsItem FromItemsItemVariant3(global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>? value) => new ItemsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4> value) => new ItemsItem((global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>?(ItemsItem @this) => @this.ItemsItemVariant4;

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>? value)
        {
            ItemsItemVariant4 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemsItem FromItemsItemVariant4(global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>? value) => new ItemsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5> value) => new ItemsItem((global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>?(ItemsItem @this) => @this.ItemsItemVariant5;

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>? value)
        {
            ItemsItemVariant5 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemsItem FromItemsItemVariant5(global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>? value) => new ItemsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6> value) => new ItemsItem((global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>?(ItemsItem @this) => @this.ItemsItemVariant6;

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>? value)
        {
            ItemsItemVariant6 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemsItem FromItemsItemVariant6(global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>? value) => new ItemsItem(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7> value) => new ItemsItem((global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>?(ItemsItem @this) => @this.ItemsItemVariant7;

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>? value)
        {
            ItemsItemVariant7 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ItemsItem FromItemsItemVariant7(global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>? value) => new ItemsItem(value);

        /// <summary>
        ///
        /// </summary>
        public ItemsItem(
            global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>? itemsItemVariant1,
            global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>? itemsItemVariant2,
            global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>? itemsItemVariant3,
            global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>? itemsItemVariant4,
            global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>? itemsItemVariant5,
            global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>? itemsItemVariant6,
            global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>? itemsItemVariant7
            )
        {
            ItemsItemVariant1 = itemsItemVariant1;
            ItemsItemVariant2 = itemsItemVariant2;
            ItemsItemVariant3 = itemsItemVariant3;
            ItemsItemVariant4 = itemsItemVariant4;
            ItemsItemVariant5 = itemsItemVariant5;
            ItemsItemVariant6 = itemsItemVariant6;
            ItemsItemVariant7 = itemsItemVariant7;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ItemsItemVariant7 as object ??
            ItemsItemVariant6 as object ??
            ItemsItemVariant5 as object ??
            ItemsItemVariant4 as object ??
            ItemsItemVariant3 as object ??
            ItemsItemVariant2 as object ??
            ItemsItemVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            ItemsItemVariant1?.ToString() ??
            ItemsItemVariant2?.ToString() ??
            ItemsItemVariant3?.ToString() ??
            ItemsItemVariant4?.ToString() ??
            ItemsItemVariant5?.ToString() ??
            ItemsItemVariant6?.ToString() ??
            ItemsItemVariant7?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsItemsItemVariant1 && !IsItemsItemVariant2 && !IsItemsItemVariant3 && !IsItemsItemVariant4 && !IsItemsItemVariant5 && !IsItemsItemVariant6 && !IsItemsItemVariant7 || !IsItemsItemVariant1 && IsItemsItemVariant2 && !IsItemsItemVariant3 && !IsItemsItemVariant4 && !IsItemsItemVariant5 && !IsItemsItemVariant6 && !IsItemsItemVariant7 || !IsItemsItemVariant1 && !IsItemsItemVariant2 && IsItemsItemVariant3 && !IsItemsItemVariant4 && !IsItemsItemVariant5 && !IsItemsItemVariant6 && !IsItemsItemVariant7 || !IsItemsItemVariant1 && !IsItemsItemVariant2 && !IsItemsItemVariant3 && IsItemsItemVariant4 && !IsItemsItemVariant5 && !IsItemsItemVariant6 && !IsItemsItemVariant7 || !IsItemsItemVariant1 && !IsItemsItemVariant2 && !IsItemsItemVariant3 && !IsItemsItemVariant4 && IsItemsItemVariant5 && !IsItemsItemVariant6 && !IsItemsItemVariant7 || !IsItemsItemVariant1 && !IsItemsItemVariant2 && !IsItemsItemVariant3 && !IsItemsItemVariant4 && !IsItemsItemVariant5 && IsItemsItemVariant6 && !IsItemsItemVariant7 || !IsItemsItemVariant1 && !IsItemsItemVariant2 && !IsItemsItemVariant3 && !IsItemsItemVariant4 && !IsItemsItemVariant5 && !IsItemsItemVariant6 && IsItemsItemVariant7;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>?, TResult>? itemsItemVariant1 = null,
            global::System.Func<global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>?, TResult>? itemsItemVariant2 = null,
            global::System.Func<global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>?, TResult>? itemsItemVariant3 = null,
            global::System.Func<global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>?, TResult>? itemsItemVariant4 = null,
            global::System.Func<global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>?, TResult>? itemsItemVariant5 = null,
            global::System.Func<global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>?, TResult>? itemsItemVariant6 = null,
            global::System.Func<global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>?, TResult>? itemsItemVariant7 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ItemsItemVariant1 is { } __value0 && itemsItemVariant1 != null)
            {
                return itemsItemVariant1(__value0);
            }
            else if (ItemsItemVariant2 is { } __value1 && itemsItemVariant2 != null)
            {
                return itemsItemVariant2(__value1);
            }
            else if (ItemsItemVariant3 is { } __value2 && itemsItemVariant3 != null)
            {
                return itemsItemVariant3(__value2);
            }
            else if (ItemsItemVariant4 is { } __value3 && itemsItemVariant4 != null)
            {
                return itemsItemVariant4(__value3);
            }
            else if (ItemsItemVariant5 is { } __value4 && itemsItemVariant5 != null)
            {
                return itemsItemVariant5(__value4);
            }
            else if (ItemsItemVariant6 is { } __value5 && itemsItemVariant6 != null)
            {
                return itemsItemVariant6(__value5);
            }
            else if (ItemsItemVariant7 is { } __value6 && itemsItemVariant7 != null)
            {
                return itemsItemVariant7(__value6);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>?>? itemsItemVariant1 = null,

            global::System.Action<global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>?>? itemsItemVariant2 = null,

            global::System.Action<global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>?>? itemsItemVariant3 = null,

            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>?>? itemsItemVariant4 = null,

            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>?>? itemsItemVariant5 = null,

            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>?>? itemsItemVariant6 = null,

            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>?>? itemsItemVariant7 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ItemsItemVariant1 is { } __value0)
            {
                itemsItemVariant1?.Invoke(__value0);
            }
            else if (ItemsItemVariant2 is { } __value1)
            {
                itemsItemVariant2?.Invoke(__value1);
            }
            else if (ItemsItemVariant3 is { } __value2)
            {
                itemsItemVariant3?.Invoke(__value2);
            }
            else if (ItemsItemVariant4 is { } __value3)
            {
                itemsItemVariant4?.Invoke(__value3);
            }
            else if (ItemsItemVariant5 is { } __value4)
            {
                itemsItemVariant5?.Invoke(__value4);
            }
            else if (ItemsItemVariant6 is { } __value5)
            {
                itemsItemVariant6?.Invoke(__value5);
            }
            else if (ItemsItemVariant7 is { } __value6)
            {
                itemsItemVariant7?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>?>? itemsItemVariant1 = null,
            global::System.Action<global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>?>? itemsItemVariant2 = null,
            global::System.Action<global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>?>? itemsItemVariant3 = null,
            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>?>? itemsItemVariant4 = null,
            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>?>? itemsItemVariant5 = null,
            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>?>? itemsItemVariant6 = null,
            global::System.Action<global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>?>? itemsItemVariant7 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (ItemsItemVariant1 is { } __value0)
            {
                itemsItemVariant1?.Invoke(__value0);
            }
            else if (ItemsItemVariant2 is { } __value1)
            {
                itemsItemVariant2?.Invoke(__value1);
            }
            else if (ItemsItemVariant3 is { } __value2)
            {
                itemsItemVariant3?.Invoke(__value2);
            }
            else if (ItemsItemVariant4 is { } __value3)
            {
                itemsItemVariant4?.Invoke(__value3);
            }
            else if (ItemsItemVariant5 is { } __value4)
            {
                itemsItemVariant5?.Invoke(__value4);
            }
            else if (ItemsItemVariant6 is { } __value5)
            {
                itemsItemVariant6?.Invoke(__value5);
            }
            else if (ItemsItemVariant7 is { } __value6)
            {
                itemsItemVariant7?.Invoke(__value6);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                ItemsItemVariant1,
                typeof(global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>),
                ItemsItemVariant2,
                typeof(global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>),
                ItemsItemVariant3,
                typeof(global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>),
                ItemsItemVariant4,
                typeof(global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>),
                ItemsItemVariant5,
                typeof(global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>),
                ItemsItemVariant6,
                typeof(global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>),
                ItemsItemVariant7,
                typeof(global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>),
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
        public bool Equals(ItemsItem other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Spotify.AllOf<global::Spotify.TrackObject?, global::Spotify.SearchResponseBestMatchItem>?>.Default.Equals(ItemsItemVariant1, other.ItemsItemVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.AllOf<global::Spotify.ArtistObject, global::Spotify.SearchResponseBestMatchItem2>?>.Default.Equals(ItemsItemVariant2, other.ItemsItemVariant2) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.AllOf<global::Spotify.AlbumObject?, global::Spotify.SearchResponseBestMatchItem3>?>.Default.Equals(ItemsItemVariant3, other.ItemsItemVariant3) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.AllOf<global::Spotify.SimplifiedPlaylistObject, global::Spotify.SearchResponseBestMatchItem4>?>.Default.Equals(ItemsItemVariant4, other.ItemsItemVariant4) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.AllOf<global::Spotify.SimplifiedShowObject?, global::Spotify.SearchResponseBestMatchItem5>?>.Default.Equals(ItemsItemVariant5, other.ItemsItemVariant5) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.AllOf<global::Spotify.SimplifiedEpisodeObject?, global::Spotify.SearchResponseBestMatchItem6>?>.Default.Equals(ItemsItemVariant6, other.ItemsItemVariant6) &&
                global::System.Collections.Generic.EqualityComparer<global::Spotify.AllOf<global::Spotify.SimplifiedAudiobookObject?, global::Spotify.SearchResponseBestMatchItem7>?>.Default.Equals(ItemsItemVariant7, other.ItemsItemVariant7)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ItemsItem obj1, ItemsItem obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ItemsItem>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ItemsItem obj1, ItemsItem obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ItemsItem o && Equals(o);
        }
    }
}
