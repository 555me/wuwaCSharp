using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAssistCharacterMoveTypeJsonConverter : JsonConverter<EAssistCharacterMoveType>
{
	public override EAssistCharacterMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAssistCharacterMoveType.Navigation;
		}
		return EAssistCharacterMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAssistCharacterMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
