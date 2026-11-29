using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Core.Common;

public class HashSetJsonConverter<T> : JsonConverter<HashSet<T>>
{
	public override HashSet<T> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType != JsonTokenType.StartArray)
		{
			throw new JsonException($"Expected StartArray, got {reader.TokenType}");
		}
		HashSet<T> hashSet = new HashSet<T>();
		while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
		{
			T val = JsonSerializer.Deserialize<T>(ref reader, options);
			if (val != null)
			{
				hashSet.Add(val);
			}
		}
		return hashSet;
	}

	public override void Write(Utf8JsonWriter writer, HashSet<T> value, JsonSerializerOptions options)
	{
		T[] array = new T[value.Count];
		value.CopyTo(array);
		JsonSerializer.Serialize(writer, array, options);
	}
}
