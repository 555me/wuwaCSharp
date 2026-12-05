using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESunSpiritGearRoundTripTypeJsonConverter : JsonConverter<ESunSpiritGearRoundTripType>
{
	public override ESunSpiritGearRoundTripType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESunSpiritGearRoundTripType.FlyToGear;
		}
		return ESunSpiritGearRoundTripTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESunSpiritGearRoundTripType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
