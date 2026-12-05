using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Core.Common;

public class ArrayToKvpConverter<TKey, TValue> : JsonConverter<KeyValuePair<TKey, TValue>>
{
	public override KeyValuePair<TKey, TValue> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException("Expected array start");
		}
		reader.Read();
		TKey? key = JsonSerializer.Deserialize<TKey>(ref reader, options);
		reader.Read();
		TValue value = JsonSerializer.Deserialize<TValue>(ref reader, options);
		reader.Read();
		if (reader.TokenType != JsonTokenType.EndArray)
		{
			throw new JsonException("Expected array end");
		}
		return new KeyValuePair<TKey, TValue>(key, value);
	}

	public override void Write(Utf8JsonWriter writer, KeyValuePair<TKey, TValue> value, JsonSerializerOptions options)
	{
		writer.WriteStartArray();
		JsonSerializer.Serialize(writer, value.Key, options);
		JsonSerializer.Serialize(writer, value.Value, options);
		writer.WriteEndArray();
	}
}
