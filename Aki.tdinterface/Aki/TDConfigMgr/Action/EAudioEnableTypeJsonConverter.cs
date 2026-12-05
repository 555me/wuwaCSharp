using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAudioEnableTypeJsonConverter : JsonConverter<EAudioEnableType>
{
	public override EAudioEnableType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAudioEnableType.Enable;
		}
		return EAudioEnableTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAudioEnableType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
