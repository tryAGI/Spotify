#nullable enable

namespace Spotify.JsonConverters
{
    /// <inheritdoc />
    public sealed class SearchResponseBestMatchItemType7NullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Spotify.SearchResponseBestMatchItemType7?>
    {
        /// <inheritdoc />
        public override global::Spotify.SearchResponseBestMatchItemType7? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Spotify.SearchResponseBestMatchItemType7Extensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Spotify.SearchResponseBestMatchItemType7)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Spotify.SearchResponseBestMatchItemType7?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Spotify.SearchResponseBestMatchItemType7? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Spotify.SearchResponseBestMatchItemType7Extensions.ToValueString(value.Value));
            }
        }
    }
}
