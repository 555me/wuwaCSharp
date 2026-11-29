using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EFlipperConditionStepJsonConverter : JsonConverter<EFlipperConditionStep>
{
	public override EFlipperConditionStep Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFlipperConditionStep.Fight;
		}
		return EFlipperConditionStepExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFlipperConditionStep value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
