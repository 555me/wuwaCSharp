using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPatrolPositionRefreshTriggerTypeJsonConverter : JsonConverter<EPatrolPositionRefreshTriggerType>
{
	public override EPatrolPositionRefreshTriggerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPatrolPositionRefreshTriggerType.EntityAwake;
		}
		return EPatrolPositionRefreshTriggerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPatrolPositionRefreshTriggerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
