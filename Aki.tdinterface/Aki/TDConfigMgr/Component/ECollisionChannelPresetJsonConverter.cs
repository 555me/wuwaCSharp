using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECollisionChannelPresetJsonConverter : JsonConverter<ECollisionChannelPreset>
{
	public override ECollisionChannelPreset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECollisionChannelPreset.CanBePassedThrough;
		}
		return ECollisionChannelPresetExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECollisionChannelPreset value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
