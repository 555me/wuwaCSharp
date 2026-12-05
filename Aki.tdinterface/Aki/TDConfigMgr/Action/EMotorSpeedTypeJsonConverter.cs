using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMotorSpeedTypeJsonConverter : JsonConverter<EMotorSpeedType>
{
	public override EMotorSpeedType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorSpeedType.TargetSpeed;
		}
		return EMotorSpeedTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorSpeedType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
