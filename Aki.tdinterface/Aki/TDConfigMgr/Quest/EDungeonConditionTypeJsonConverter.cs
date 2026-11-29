using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EDungeonConditionTypeJsonConverter : JsonConverter<EDungeonConditionType>
{
	public override EDungeonConditionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDungeonConditionType.DungeonSubType;
		}
		return EDungeonConditionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDungeonConditionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
