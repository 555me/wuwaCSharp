using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENearbyTrackingTextureJsonConverter : JsonConverter<ENearbyTrackingTexture>
{
	public override ENearbyTrackingTexture Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENearbyTrackingTexture.BigTeleporter;
		}
		return ENearbyTrackingTextureExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENearbyTrackingTexture value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
