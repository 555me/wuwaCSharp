using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPilotThrowPointVisualTypeJsonConverter : JsonConverter<EPilotThrowPointVisualType>
{
	public override EPilotThrowPointVisualType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPilotThrowPointVisualType.Normal;
		}
		return EPilotThrowPointVisualTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPilotThrowPointVisualType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
