using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERoleTowerConditionStepJsonConverter : JsonConverter<ERoleTowerConditionStep>
{
	public override ERoleTowerConditionStep Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoleTowerConditionStep.Prepare;
		}
		return ERoleTowerConditionStepExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoleTowerConditionStep value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
