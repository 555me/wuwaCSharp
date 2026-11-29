using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EUiOperationTypeJsonConverter : JsonConverter<EUiOperationType>
{
	public override EUiOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EUiOperationType.Enable;
		}
		return EUiOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EUiOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
