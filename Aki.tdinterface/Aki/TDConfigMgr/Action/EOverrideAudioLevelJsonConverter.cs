using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EOverrideAudioLevelJsonConverter : JsonConverter<EOverrideAudioLevel>
{
	public override EOverrideAudioLevel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EOverrideAudioLevel.LevelA;
		}
		return EOverrideAudioLevelExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EOverrideAudioLevel value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
