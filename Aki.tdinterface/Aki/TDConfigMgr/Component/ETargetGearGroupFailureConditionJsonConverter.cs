using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETargetGearGroupFailureConditionJsonConverter : JsonConverter<ETargetGearGroupFailureCondition>
{
	public override ETargetGearGroupFailureCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETargetGearGroupFailureCondition.ArbitraryState;
		}
		return ETargetGearGroupFailureConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETargetGearGroupFailureCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
