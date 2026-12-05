using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETurntableConnectorGameplayTypeJsonConverter : JsonConverter<ETurntableConnectorGameplayType>
{
	public override ETurntableConnectorGameplayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETurntableConnectorGameplayType.CircuitConnect;
		}
		return ETurntableConnectorGameplayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETurntableConnectorGameplayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
