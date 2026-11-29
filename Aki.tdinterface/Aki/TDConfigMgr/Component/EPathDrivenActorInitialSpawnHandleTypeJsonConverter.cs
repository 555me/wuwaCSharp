using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPathDrivenActorInitialSpawnHandleTypeJsonConverter : JsonConverter<EPathDrivenActorInitialSpawnHandleType>
{
	public override EPathDrivenActorInitialSpawnHandleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation;
		}
		return EPathDrivenActorInitialSpawnHandleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPathDrivenActorInitialSpawnHandleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
