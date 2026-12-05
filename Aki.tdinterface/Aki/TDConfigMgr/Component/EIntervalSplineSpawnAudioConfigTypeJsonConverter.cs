using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EIntervalSplineSpawnAudioConfigTypeJsonConverter : JsonConverter<EIntervalSplineSpawnAudioConfigType>
{
	public override EIntervalSplineSpawnAudioConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EIntervalSplineSpawnAudioConfigType.AllActorAddAudio;
		}
		return EIntervalSplineSpawnAudioConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EIntervalSplineSpawnAudioConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
