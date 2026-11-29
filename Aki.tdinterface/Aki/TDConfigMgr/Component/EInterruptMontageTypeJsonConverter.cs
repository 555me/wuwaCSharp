using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInterruptMontageTypeJsonConverter : JsonConverter<EInterruptMontageType>
{
	public override EInterruptMontageType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInterruptMontageType.InterruptAtEnd;
		}
		return EInterruptMontageTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInterruptMontageType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
