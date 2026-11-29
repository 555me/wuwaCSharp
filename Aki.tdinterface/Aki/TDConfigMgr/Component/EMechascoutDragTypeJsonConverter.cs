using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMechascoutDragTypeJsonConverter : JsonConverter<EMechascoutDragType>
{
	public override EMechascoutDragType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMechascoutDragType.Instant;
		}
		return EMechascoutDragTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMechascoutDragType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
