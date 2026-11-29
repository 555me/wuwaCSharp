using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EQuestScheduleUiTypeJsonConverter : JsonConverter<EQuestScheduleUiType>
{
	public override EQuestScheduleUiType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EQuestScheduleUiType.Task;
		}
		return EQuestScheduleUiTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EQuestScheduleUiType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
