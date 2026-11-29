using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class NumberConverter : JsonConverter<Number>
{
	public override Number Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType != JsonTokenType.Number)
		{
			throw new JsonException($"[LRX]无法将 token 类型 '{reader.TokenType}' 反序列化为 Number");
		}
		if (reader.TryGetInt64(out var value))
		{
			return Number.FromInt((int)value);
		}
		if (reader.TryGetDouble(out var value2))
		{
			return Number.FromDouble(value2);
		}
		throw new JsonException($"[LRX]无法将 token 类型 '{reader.TokenType}' 反序列化为 Number");
	}

	public override void Write(Utf8JsonWriter writer, Number value, JsonSerializerOptions options)
	{
		if (value.IsInt())
		{
			writer.WriteNumberValue(value.GetLong());
		}
		else
		{
			writer.WriteNumberValue(value.GetDouble());
		}
	}
}
