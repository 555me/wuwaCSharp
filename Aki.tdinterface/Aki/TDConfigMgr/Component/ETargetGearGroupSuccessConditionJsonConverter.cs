using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETargetGearGroupSuccessConditionJsonConverter : JsonConverter<ETargetGearGroupSuccessCondition>
{
	public override ETargetGearGroupSuccessCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETargetGearGroupSuccessCondition.SameSpecificState;
		}
		return ETargetGearGroupSuccessConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETargetGearGroupSuccessCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
