using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiveScOperationTypeJsonConverter : JsonConverter<ELiveScOperationType>
{
	public override ELiveScOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiveScOperationType.Send;
		}
		return ELiveScOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiveScOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
