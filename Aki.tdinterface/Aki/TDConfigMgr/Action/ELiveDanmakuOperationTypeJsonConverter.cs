using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveDanmakuOperationTypeJsonConverter : JsonConverter<ELiveDanmakuOperationType>
{
	public override ELiveDanmakuOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveDanmakuOperationType.Load;
		}
		return ELiveDanmakuOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveDanmakuOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
