using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECameraOperationTypeJsonConverter : JsonConverter<ECameraOperationType>
{
	public override ECameraOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECameraOperationType.Enable;
		}
		return ECameraOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECameraOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
