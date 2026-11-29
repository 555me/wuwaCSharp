using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EWuWaGoHintStepTypeJsonConverter : JsonConverter<EWuWaGoHintStepType>
{
	public override EWuWaGoHintStepType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWuWaGoHintStepType.Move;
		}
		return EWuWaGoHintStepTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWuWaGoHintStepType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
