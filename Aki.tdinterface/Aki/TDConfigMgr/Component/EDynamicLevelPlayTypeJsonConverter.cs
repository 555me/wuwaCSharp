using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EDynamicLevelPlayTypeJsonConverter : JsonConverter<EDynamicLevelPlayType>
{
	public override EDynamicLevelPlayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDynamicLevelPlayType.DarkTide;
		}
		return EDynamicLevelPlayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDynamicLevelPlayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
