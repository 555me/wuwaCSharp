using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESurvivorsRougeConditionStepJsonConverter : JsonConverter<ESurvivorsRougeConditionStep>
{
	public override ESurvivorsRougeConditionStep Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESurvivorsRougeConditionStep.Prepare;
		}
		return ESurvivorsRougeConditionStepExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESurvivorsRougeConditionStep value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
