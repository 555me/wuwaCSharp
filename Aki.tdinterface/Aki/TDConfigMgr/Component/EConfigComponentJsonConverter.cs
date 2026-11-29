using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EConfigComponentJsonConverter : JsonConverter<EConfigComponent>
{
	public override EConfigComponent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EConfigComponent.AirWallSpawnerComponent;
		}
		return EConfigComponentExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EConfigComponent value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
