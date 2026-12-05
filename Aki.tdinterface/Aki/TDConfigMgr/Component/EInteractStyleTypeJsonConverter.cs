using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInteractStyleTypeJsonConverter : JsonConverter<EInteractStyleType>
{
	public override EInteractStyleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractStyleType.Panorama;
		}
		return EInteractStyleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractStyleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
