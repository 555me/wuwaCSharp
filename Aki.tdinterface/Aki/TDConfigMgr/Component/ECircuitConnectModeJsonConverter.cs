using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECircuitConnectModeJsonConverter : JsonConverter<ECircuitConnectMode>
{
	public override ECircuitConnectMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECircuitConnectMode.TwoRings;
		}
		return ECircuitConnectModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECircuitConnectMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
