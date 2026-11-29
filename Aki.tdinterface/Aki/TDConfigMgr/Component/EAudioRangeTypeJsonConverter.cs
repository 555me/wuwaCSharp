using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAudioRangeTypeJsonConverter : JsonConverter<EAudioRangeType>
{
	public override EAudioRangeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAudioRangeType.SceneActorRefComp;
		}
		return EAudioRangeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAudioRangeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
