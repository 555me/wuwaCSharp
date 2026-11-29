using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EDetectionFrequencyJsonConverter : JsonConverter<EDetectionFrequency>
{
	public override EDetectionFrequency Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDetectionFrequency.Low;
		}
		return EDetectionFrequencyExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDetectionFrequency value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
