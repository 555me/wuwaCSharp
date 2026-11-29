using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMotorParamsChangeTypeJsonConverter : JsonConverter<EMotorParamsChangeType>
{
	public override EMotorParamsChangeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorParamsChangeType.SpeedUp;
		}
		return EMotorParamsChangeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorParamsChangeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
