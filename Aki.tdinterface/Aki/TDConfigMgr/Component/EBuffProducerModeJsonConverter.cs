using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EBuffProducerModeJsonConverter : JsonConverter<EBuffProducerMode>
{
	public override EBuffProducerMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBuffProducerMode.Immediate;
		}
		return EBuffProducerModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBuffProducerMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
