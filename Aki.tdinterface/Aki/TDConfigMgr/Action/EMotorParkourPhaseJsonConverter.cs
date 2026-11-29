using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMotorParkourPhaseJsonConverter : JsonConverter<EMotorParkourPhase>
{
	public override EMotorParkourPhase Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorParkourPhase.Start;
		}
		return EMotorParkourPhaseExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorParkourPhase value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
