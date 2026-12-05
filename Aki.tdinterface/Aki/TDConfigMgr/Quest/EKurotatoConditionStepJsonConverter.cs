using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EKurotatoConditionStepJsonConverter : JsonConverter<EKurotatoConditionStep>
{
	public override EKurotatoConditionStep Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EKurotatoConditionStep.Prepare;
		}
		return EKurotatoConditionStepExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EKurotatoConditionStep value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
