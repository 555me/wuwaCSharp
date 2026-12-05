using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMoveEventJsonConverter : JsonConverter<EMoveEvent>
{
	public override EMoveEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMoveEvent.Walk;
		}
		return EMoveEventExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMoveEvent value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
