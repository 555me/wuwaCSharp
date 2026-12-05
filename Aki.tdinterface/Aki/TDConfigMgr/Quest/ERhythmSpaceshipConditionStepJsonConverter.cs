using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERhythmSpaceshipConditionStepJsonConverter : JsonConverter<ERhythmSpaceshipConditionStep>
{
	public override ERhythmSpaceshipConditionStep Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERhythmSpaceshipConditionStep.Interact;
		}
		return ERhythmSpaceshipConditionStepExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERhythmSpaceshipConditionStep value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
