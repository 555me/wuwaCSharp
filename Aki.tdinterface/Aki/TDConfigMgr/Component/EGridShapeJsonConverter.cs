using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGridShapeJsonConverter : JsonConverter<EGridShape>
{
	public override EGridShape Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGridShape.Vertical;
		}
		return EGridShapeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGridShape value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
