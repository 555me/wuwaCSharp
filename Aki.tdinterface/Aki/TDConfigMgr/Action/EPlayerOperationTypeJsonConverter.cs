using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlayerOperationTypeJsonConverter : JsonConverter<EPlayerOperationType>
{
	public override EPlayerOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerOperationType.EnableAll;
		}
		return EPlayerOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
