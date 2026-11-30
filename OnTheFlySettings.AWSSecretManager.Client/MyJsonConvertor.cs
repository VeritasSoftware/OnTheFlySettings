using System;
using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OnTheFlySettings.AWSSecretManager.Client
{
    public class MyJsonConverter : JsonConverter<string>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString();

                case JsonTokenType.Number:
                    ReadOnlySpan<byte> span = reader.HasValueSequence ? reader.ValueSequence.ToArray() : reader.ValueSpan;
                    return Encoding.UTF8.GetString(span.ToArray());

                case JsonTokenType.True:
                    return "true"; // Or bool.TrueString ("True") depending on your casing preference

                case JsonTokenType.False:
                    return "false"; // Or bool.FalseString ("False")

                case JsonTokenType.Null:
                    return null;

                default:
                    throw new JsonException($"Unexpected token {reader.TokenType} when parsing string.");
            }
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}
