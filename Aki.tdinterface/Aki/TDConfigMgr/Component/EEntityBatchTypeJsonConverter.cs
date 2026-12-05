using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EEntityBatchTypeJsonConverter : JsonConverter<EEntityBatchType>
{
	public override EEntityBatchType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEntityBatchType.EntityList;
		}
		return EEntityBatchTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEntityBatchType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
