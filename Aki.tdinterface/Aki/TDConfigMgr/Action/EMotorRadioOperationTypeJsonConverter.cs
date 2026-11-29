using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMotorRadioOperationTypeJsonConverter : JsonConverter<EMotorRadioOperationType>
{
	public override EMotorRadioOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorRadioOperationType.EnableAll;
		}
		return EMotorRadioOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorRadioOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
