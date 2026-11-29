using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAkEventTypeJsonConverter : JsonConverter<EAkEventType>
{
	public override EAkEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAkEventType.Point;
		}
		return EAkEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAkEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
