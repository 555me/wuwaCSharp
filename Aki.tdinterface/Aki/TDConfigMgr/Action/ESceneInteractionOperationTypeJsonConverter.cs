using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESceneInteractionOperationTypeJsonConverter : JsonConverter<ESceneInteractionOperationType>
{
	public override ESceneInteractionOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneInteractionOperationType.Enable;
		}
		return ESceneInteractionOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneInteractionOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
