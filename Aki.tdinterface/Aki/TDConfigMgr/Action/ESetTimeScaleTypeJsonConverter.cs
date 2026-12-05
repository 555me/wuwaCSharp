using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetTimeScaleTypeJsonConverter : JsonConverter<ESetTimeScaleType>
{
	public override ESetTimeScaleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetTimeScaleType.Open;
		}
		return ESetTimeScaleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetTimeScaleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
