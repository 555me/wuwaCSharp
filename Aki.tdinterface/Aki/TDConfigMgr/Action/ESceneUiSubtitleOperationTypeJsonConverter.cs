using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESceneUiSubtitleOperationTypeJsonConverter : JsonConverter<ESceneUiSubtitleOperationType>
{
	public override ESceneUiSubtitleOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneUiSubtitleOperationType.Spawn;
		}
		return ESceneUiSubtitleOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneUiSubtitleOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
