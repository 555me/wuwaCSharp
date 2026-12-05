using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECharacterConnectorLogicTypeJsonConverter : JsonConverter<ECharacterConnectorLogicType>
{
	public override ECharacterConnectorLogicType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECharacterConnectorLogicType.Range;
		}
		return ECharacterConnectorLogicTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECharacterConnectorLogicType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
