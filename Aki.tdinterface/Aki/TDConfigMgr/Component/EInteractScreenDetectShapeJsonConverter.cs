using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInteractScreenDetectShapeJsonConverter : JsonConverter<EInteractScreenDetectShape>
{
	public override EInteractScreenDetectShape Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractScreenDetectShape.Circle;
		}
		return EInteractScreenDetectShapeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractScreenDetectShape value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
