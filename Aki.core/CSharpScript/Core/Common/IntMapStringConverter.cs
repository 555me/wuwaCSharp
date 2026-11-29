using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Core.Common;

public class IntMapStringConverter : JsonConverter<Dictionary<int, int>>
{
	public override Dictionary<int, int> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null)
		{
			return null;
		}
		if (reader.TokenType != JsonTokenType.String)
		{
			throw new JsonException($"Expected String token, got {reader.TokenType}");
		}
		string text = reader.GetString();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (string.IsNullOrEmpty(text))
		{
			return dictionary;
		}
		string[] array = text.Replace("[", "").Replace("]", "").Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length == 2)
			{
				dictionary[int.Parse(array2[0])] = int.Parse(array2[1]);
			}
		}
		return dictionary;
	}

	public override void Write(Utf8JsonWriter writer, Dictionary<int, int> value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value, options);
	}
}
