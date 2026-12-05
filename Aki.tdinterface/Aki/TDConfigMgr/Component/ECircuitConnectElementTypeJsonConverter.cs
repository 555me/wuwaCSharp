using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECircuitConnectElementTypeJsonConverter : JsonConverter<ECircuitConnectElementType>
{
	public override ECircuitConnectElementType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECircuitConnectElementType.Straight;
		}
		return ECircuitConnectElementTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECircuitConnectElementType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
