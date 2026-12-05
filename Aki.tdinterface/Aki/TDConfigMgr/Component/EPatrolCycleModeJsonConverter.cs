using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPatrolCycleModeJsonConverter : JsonConverter<EPatrolCycleMode>
{
	public override EPatrolCycleMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPatrolCycleMode.Loop;
		}
		return EPatrolCycleModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPatrolCycleMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
