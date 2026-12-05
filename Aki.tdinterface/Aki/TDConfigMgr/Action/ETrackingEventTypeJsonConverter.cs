using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETrackingEventTypeJsonConverter : JsonConverter<ETrackingEventType>
{
	public override ETrackingEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrackingEventType.EasterEgg;
		}
		return ETrackingEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrackingEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
