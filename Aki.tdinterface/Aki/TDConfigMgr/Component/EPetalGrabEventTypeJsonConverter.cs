using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPetalGrabEventTypeJsonConverter : JsonConverter<EPetalGrabEventType>
{
	public override EPetalGrabEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPetalGrabEventType.Grabbed;
		}
		return EPetalGrabEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPetalGrabEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
