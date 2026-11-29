using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESceneItemSeqEventCbTypeJsonConverter : JsonConverter<ESceneItemSeqEventCbType>
{
	public override ESceneItemSeqEventCbType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneItemSeqEventCbType.ANS;
		}
		return ESceneItemSeqEventCbTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneItemSeqEventCbType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
