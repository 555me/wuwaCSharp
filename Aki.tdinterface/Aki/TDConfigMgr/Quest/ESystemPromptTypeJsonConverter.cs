using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESystemPromptTypeJsonConverter : JsonConverter<ESystemPromptType>
{
	public override ESystemPromptType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESystemPromptType.AreaName;
		}
		return ESystemPromptTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESystemPromptType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
