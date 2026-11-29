using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EConnectorLogicTypeJsonConverter : JsonConverter<EConnectorLogicType>
{
	public override EConnectorLogicType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EConnectorLogicType.Range;
		}
		return EConnectorLogicTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EConnectorLogicType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
