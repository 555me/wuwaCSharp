using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELevelAiCycleModeJsonConverter : JsonConverter<ELevelAiCycleMode>
{
	public override ELevelAiCycleMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELevelAiCycleMode.Loop;
		}
		return ELevelAiCycleModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELevelAiCycleMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
