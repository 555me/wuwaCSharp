using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPoisonCircleOperationTypeJsonConverter : JsonConverter<EPoisonCircleOperationType>
{
	public override EPoisonCircleOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPoisonCircleOperationType.Start;
		}
		return EPoisonCircleOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPoisonCircleOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
