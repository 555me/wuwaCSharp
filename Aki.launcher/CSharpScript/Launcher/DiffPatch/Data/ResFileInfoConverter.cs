using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class ResFileInfoConverter : JsonConverter<ResFileInfo>
{
	public override ResFileInfo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null)
		{
			return new ResFileInfo();
		}
		if (reader.TokenType != JsonTokenType.StartObject)
		{
			throw new JsonException($"Expected StartObject, found {reader.TokenType}");
		}
		ResFileInfo resFileInfo = new ResFileInfo();
		while (reader.Read())
		{
			if (reader.TokenType == JsonTokenType.EndObject)
			{
				return resFileInfo;
			}
			if (reader.TokenType != JsonTokenType.PropertyName)
			{
				throw new JsonException($"Expected PropertyName, found {reader.TokenType}");
			}
			string text = reader.GetString();
			reader.Read();
			switch (text)
			{
			case "Name":
				resFileInfo.Name = ((reader.TokenType == JsonTokenType.Null) ? "" : (reader.GetString() ?? ""));
				break;
			case "Size":
				if (reader.TokenType == JsonTokenType.Number)
				{
					resFileInfo.Size = reader.GetInt64();
				}
				else if (reader.TokenType == JsonTokenType.String)
				{
					string text2 = reader.GetString();
					if (!string.IsNullOrEmpty(text2) && text2.StartsWith("__kr_long__"))
					{
						long.TryParse(text2.AsSpan("__kr_long__".Length), out var result);
						resFileInfo.Size = result;
					}
				}
				else
				{
					resFileInfo.Size = 0L;
				}
				break;
			case "Hash":
				resFileInfo.Hash = ((reader.TokenType == JsonTokenType.Null) ? "" : (reader.GetString() ?? ""));
				break;
			default:
				reader.Skip();
				break;
			}
		}
		throw new JsonException("Unexpected end of JSON input");
	}

	public override void Write(Utf8JsonWriter writer, ResFileInfo value, JsonSerializerOptions options)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("Name");
		writer.WriteStringValue(value.Name ?? "");
		writer.WritePropertyName("Size");
		writer.WriteStringValue("__kr_long__" + value.Size);
		writer.WritePropertyName("Hash");
		writer.WriteStringValue(value.Hash ?? "");
		writer.WriteEndObject();
	}
}
