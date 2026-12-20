using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EInteractIconStyleTypeJsonConverter : JsonConverter<EInteractIconStyleType>
{
	public override EInteractIconStyleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractIconStyleType.VisionSetSelect;
		}
		return EInteractIconStyleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractIconStyleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
