#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Spotify.JsonConverters
{
    /// <inheritdoc />
    public class GetUsersTopArtistsAndTracksResponseItemJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Spotify.GetUsersTopArtistsAndTracksResponseItem>
    {
        /// <inheritdoc />
        public override global::Spotify.GetUsersTopArtistsAndTracksResponseItem Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("external_urls")) __score0++;
            if (__jsonProps.Contains("href")) __score0++;
            if (__jsonProps.Contains("id")) __score0++;
            if (__jsonProps.Contains("images")) __score0++;
            if (__jsonProps.Contains("name")) __score0++;
            if (__jsonProps.Contains("type")) __score0++;
            if (__jsonProps.Contains("uri")) __score0++;
            var __score1 = 0;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }

            global::Spotify.ArtistObject? artist = default;
            global::Spotify.TrackObject? trackObject = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Spotify.ArtistObject), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Spotify.ArtistObject> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Spotify.ArtistObject).Name}");
                        artist = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Spotify.TrackObject), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Spotify.TrackObject> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Spotify.TrackObject).Name}");
                        trackObject = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
            }

            if (artist == null && trackObject == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Spotify.ArtistObject), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Spotify.ArtistObject> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Spotify.ArtistObject).Name}");
                    artist = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (artist == null && trackObject == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Spotify.TrackObject), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Spotify.TrackObject> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Spotify.TrackObject).Name}");
                    trackObject = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            var __value = new global::Spotify.GetUsersTopArtistsAndTracksResponseItem(
                artist,

                trackObject
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Spotify.GetUsersTopArtistsAndTracksResponseItem value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsArtist)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Spotify.ArtistObject), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Spotify.ArtistObject?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Spotify.ArtistObject).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickArtist(), typeInfo);
            }
            else if (value.IsTrackObject)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Spotify.TrackObject), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Spotify.TrackObject> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Spotify.TrackObject).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickTrackObject(), typeInfo);
            }
        }
    }
}