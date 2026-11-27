using System.Text.Json;

namespace dRofusClient.JsonConverters;

/// <summary>
/// Reads any JSON value into a string. Strings are returned as-is, numbers and booleans as their JSON text,
/// and objects or arrays as raw JSON. Use for fields whose upstream type is undocumented or inconsistent
/// (metadata type <c>unknown</c>), so one unexpected value does not fail the whole response.
/// </summary>
public sealed class LenientStringConverter : JsonConverter<string?>
{
    public override bool HandleNull => true;

    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return null;
            case JsonTokenType.String:
                return reader.GetString();
            case JsonTokenType.True:
                return "true";
            case JsonTokenType.False:
                return "false";
            default:
                using (var document = JsonDocument.ParseValue(ref reader))
                    return document.RootElement.GetRawText();
        }
    }

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue(value);
    }
}
