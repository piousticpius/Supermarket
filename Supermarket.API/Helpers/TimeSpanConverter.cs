
using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Supermarket.API.Helpers
{

    public class TimeSpanConverter : JsonConverter<TimeSpan?>
    {
        public override TimeSpan? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            var timeSpanString = reader.GetString();
            if (TimeSpan.TryParse(timeSpanString, out var timeSpan))
            {
                return timeSpan;
            }

            throw new JsonException($"Unable to convert \"{timeSpanString}\" to TimeSpan.");
        }

        public override void Write(Utf8JsonWriter writer, TimeSpan? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                writer.WriteStringValue(value.Value.ToString());
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }
}




