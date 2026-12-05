using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EFrequencyPaintLineTypeJsonConverter : JsonConverter<EFrequencyPaintLineType>
{
	public override EFrequencyPaintLineType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFrequencyPaintLineType.Straight;
		}
		return EFrequencyPaintLineTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFrequencyPaintLineType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
