using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPerformerAiMoveToTypeJsonConverter : JsonConverter<EPerformerAiMoveToType>
{
	public override EPerformerAiMoveToType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPerformerAiMoveToType.Position;
		}
		return EPerformerAiMoveToTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPerformerAiMoveToType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
