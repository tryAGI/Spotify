#nullable enable

namespace Spotify.JsonConverters
{
    /// <inheritdoc />
    public sealed class EpisodeFieldsReleaseDatePrecisionNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Spotify.EpisodeFieldsReleaseDatePrecision?>
    {
        /// <inheritdoc />
        public override global::Spotify.EpisodeFieldsReleaseDatePrecision? Read(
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
                        return global::Spotify.EpisodeFieldsReleaseDatePrecisionExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Spotify.EpisodeFieldsReleaseDatePrecision)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Spotify.EpisodeFieldsReleaseDatePrecision?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Spotify.EpisodeFieldsReleaseDatePrecision? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Spotify.EpisodeFieldsReleaseDatePrecisionExtensions.ToValueString(value.Value));
            }
        }
    }
}
