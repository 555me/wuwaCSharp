using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESceneItemAiTypeJsonConverter : JsonConverter<ESceneItemAiType>
{
	public override ESceneItemAiType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneItemAiType.SceneItemPatrol;
		}
		return ESceneItemAiTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneItemAiType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
