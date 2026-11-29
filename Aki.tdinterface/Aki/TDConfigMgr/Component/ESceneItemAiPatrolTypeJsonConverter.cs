using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESceneItemAiPatrolTypeJsonConverter : JsonConverter<ESceneItemAiPatrolType>
{
	public override ESceneItemAiPatrolType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneItemAiPatrolType.ByGameTime;
		}
		return ESceneItemAiPatrolTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneItemAiPatrolType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
