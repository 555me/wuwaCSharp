using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESubScreenOperationTypeJsonConverter : JsonConverter<ESubScreenOperationType>
{
	public override ESubScreenOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESubScreenOperationType.Init;
		}
		return ESubScreenOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESubScreenOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
