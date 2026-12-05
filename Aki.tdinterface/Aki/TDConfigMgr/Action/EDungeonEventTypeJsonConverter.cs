using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDungeonEventTypeJsonConverter : JsonConverter<EDungeonEventType>
{
	public override EDungeonEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDungeonEventType.RecordTimeStamp;
		}
		return EDungeonEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDungeonEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
