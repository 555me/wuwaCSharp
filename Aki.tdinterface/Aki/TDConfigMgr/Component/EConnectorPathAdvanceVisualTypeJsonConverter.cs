using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EConnectorPathAdvanceVisualTypeJsonConverter : JsonConverter<EConnectorPathAdvanceVisualType>
{
	public override EConnectorPathAdvanceVisualType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EConnectorPathAdvanceVisualType.VasePlant;
		}
		return EConnectorPathAdvanceVisualTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EConnectorPathAdvanceVisualType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
