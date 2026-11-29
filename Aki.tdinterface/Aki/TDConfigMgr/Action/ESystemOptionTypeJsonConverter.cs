using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESystemOptionTypeJsonConverter : JsonConverter<ESystemOptionType>
{
	public override ESystemOptionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESystemOptionType.RogueRandomEvent;
		}
		return ESystemOptionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESystemOptionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
