using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMechaRailParkourInteractTypeJsonConverter : JsonConverter<EMechaRailParkourInteractType>
{
	public override EMechaRailParkourInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMechaRailParkourInteractType.Swing;
		}
		return EMechaRailParkourInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMechaRailParkourInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
