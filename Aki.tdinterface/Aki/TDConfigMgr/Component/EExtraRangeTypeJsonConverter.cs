using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EExtraRangeTypeJsonConverter : JsonConverter<EExtraRangeType>
{
	public override EExtraRangeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExtraRangeType.SunSpiritBlock;
		}
		return EExtraRangeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExtraRangeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
