using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EDarkTideBossEventTypeJsonConverter : JsonConverter<EDarkTideBossEventType>
{
	public override EDarkTideBossEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDarkTideBossEventType.XinjilemuChase;
		}
		return EDarkTideBossEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDarkTideBossEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
