using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESunSpiritGearPerformTypeJsonConverter : JsonConverter<ESunSpiritGearPerformType>
{
	public override ESunSpiritGearPerformType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESunSpiritGearPerformType.ToGearRelativePos;
		}
		return ESunSpiritGearPerformTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESunSpiritGearPerformType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
