using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESceneTextTypeJsonConverter : JsonConverter<ESceneTextType>
{
	public override ESceneTextType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneTextType.SubtitleWithVoice;
		}
		return ESceneTextTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneTextType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
