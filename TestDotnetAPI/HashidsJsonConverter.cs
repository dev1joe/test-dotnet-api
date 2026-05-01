using System.Text.Json;
using System.Text.Json.Serialization;
using HashidsNet;

namespace TestDotnetAPI;

public class HashidsJsonConverter(IHashids hashids) : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string value = reader.GetString();
        return hashids.Decode(value)[0]; // Converts "jR8vWlz" -> 1
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(hashids.Encode(value)); // Converts 1 -> "jR8vWlz"
    }
}