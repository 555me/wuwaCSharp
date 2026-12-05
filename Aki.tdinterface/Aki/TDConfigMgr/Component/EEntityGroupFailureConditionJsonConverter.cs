using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EEntityGroupFailureConditionJsonConverter : JsonConverter<EEntityGroupFailureCondition>
{
	public override EEntityGroupFailureCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEntityGroupFailureCondition.SequentialState;
		}
		return EEntityGroupFailureConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEntityGroupFailureCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
