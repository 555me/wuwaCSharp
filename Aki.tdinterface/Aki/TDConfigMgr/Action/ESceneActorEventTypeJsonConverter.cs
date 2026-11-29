using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESceneActorEventTypeJsonConverter : JsonConverter<ESceneActorEventType>
{
	public override ESceneActorEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneActorEventType.PlayMusicPlants;
		}
		return ESceneActorEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneActorEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
