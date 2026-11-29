using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EDarkTideModuleTypeJsonConverter : JsonConverter<EDarkTideModuleType>
{
	public override EDarkTideModuleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDarkTideModuleType.BossEvent;
		}
		return EDarkTideModuleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDarkTideModuleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
