using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientEventFlyingFlowerEventTypeJsonConverter : JsonConverter<EClientEventFlyingFlowerEventType>
{
	public override EClientEventFlyingFlowerEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientEventFlyingFlowerEventType.UpdateSubtitle;
		}
		return EClientEventFlyingFlowerEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientEventFlyingFlowerEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
