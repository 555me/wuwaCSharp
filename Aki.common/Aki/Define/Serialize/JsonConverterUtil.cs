using System.Text.Json;

namespace Aki.Define.Serialize;

public class JsonConverterUtil
{
	public static string GetPropertyValue(Utf8JsonReader reader, string propName)
	{
		if (reader.TokenType != JsonTokenType.StartObject)
		{
			throw new JsonException("该Json结点必须是对象: " + propName);
		}
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.GetString() != propName)
			{
				reader.Skip();
				continue;
			}
			reader.Read();
			if (reader.TokenType != JsonTokenType.String)
			{
				throw new JsonException();
			}
			return reader.GetString();
		}
		throw new JsonException("找不到属性值: " + propName);
	}

	public static string? GetPropertyValueEx(Utf8JsonReader reader, string propName)
	{
		if (reader.TokenType != JsonTokenType.StartObject)
		{
			return null;
		}
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.GetString() != propName)
			{
				reader.Skip();
				continue;
			}
			reader.Read();
			if (reader.TokenType != JsonTokenType.String)
			{
				return null;
			}
			return reader.GetString();
		}
		return null;
	}

	public static int? GetPropertyValueInt(Utf8JsonReader reader, string propName)
	{
		if (reader.TokenType != JsonTokenType.StartObject)
		{
			return null;
		}
		while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
		{
			if (reader.GetString() != propName)
			{
				reader.Skip();
				continue;
			}
			reader.Read();
			if (reader.TokenType != JsonTokenType.Number)
			{
				return null;
			}
			return reader.GetInt32();
		}
		return null;
	}
}
