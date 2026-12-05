using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAudioTypeJsonConverter : JsonConverter<EAudioType>
{
	public override EAudioType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAudioType.AudioAMB;
		}
		return EAudioTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAudioType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
