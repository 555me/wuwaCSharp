using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientEventPianoEventTypeJsonConverter : JsonConverter<EClientEventPianoEventType>
{
	public override EClientEventPianoEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientEventPianoEventType.UpdateSubtitle;
		}
		return EClientEventPianoEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientEventPianoEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
