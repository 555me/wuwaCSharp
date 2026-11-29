using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EBvbPlayerOperationTypeJsonConverter : JsonConverter<EBvbPlayerOperationType>
{
	public override EBvbPlayerOperationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBvbPlayerOperationType.BvbDeploy;
		}
		return EBvbPlayerOperationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBvbPlayerOperationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
