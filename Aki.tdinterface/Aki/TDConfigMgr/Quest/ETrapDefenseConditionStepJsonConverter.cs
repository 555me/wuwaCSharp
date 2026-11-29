using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETrapDefenseConditionStepJsonConverter : JsonConverter<ETrapDefenseConditionStep>
{
	public override ETrapDefenseConditionStep Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrapDefenseConditionStep.Reward;
		}
		return ETrapDefenseConditionStepExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrapDefenseConditionStep value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
