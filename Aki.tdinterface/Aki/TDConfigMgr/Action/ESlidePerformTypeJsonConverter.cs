using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESlidePerformTypeJsonConverter : JsonConverter<ESlidePerformType>
{
	public override ESlidePerformType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESlidePerformType.SlopeSlide;
		}
		return ESlidePerformTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESlidePerformType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
