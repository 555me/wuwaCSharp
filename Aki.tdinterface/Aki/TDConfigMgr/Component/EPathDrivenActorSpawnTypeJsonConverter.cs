using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPathDrivenActorSpawnTypeJsonConverter : JsonConverter<EPathDrivenActorSpawnType>
{
	public override EPathDrivenActorSpawnType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPathDrivenActorSpawnType.IntervalSplineSpawn;
		}
		return EPathDrivenActorSpawnTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPathDrivenActorSpawnType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
