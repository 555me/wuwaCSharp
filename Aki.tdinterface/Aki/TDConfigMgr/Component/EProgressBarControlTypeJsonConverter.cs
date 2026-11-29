using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EProgressBarControlTypeJsonConverter : JsonConverter<EProgressBarControlType>
{
	public override EProgressBarControlType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EProgressBarControlType.CaptureStrategicPoint;
		}
		return EProgressBarControlTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EProgressBarControlType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
