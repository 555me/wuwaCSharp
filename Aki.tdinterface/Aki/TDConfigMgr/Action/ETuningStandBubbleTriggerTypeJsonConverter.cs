using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETuningStandBubbleTriggerTypeJsonConverter : JsonConverter<ETuningStandBubbleTriggerType>
{
	public override ETuningStandBubbleTriggerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETuningStandBubbleTriggerType.Enter;
		}
		return ETuningStandBubbleTriggerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETuningStandBubbleTriggerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
