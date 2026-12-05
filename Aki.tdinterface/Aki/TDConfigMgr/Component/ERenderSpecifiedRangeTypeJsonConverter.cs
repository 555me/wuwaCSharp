using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ERenderSpecifiedRangeTypeJsonConverter : JsonConverter<ERenderSpecifiedRangeType>
{
	public override ERenderSpecifiedRangeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERenderSpecifiedRangeType.FlowerBridge;
		}
		return ERenderSpecifiedRangeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERenderSpecifiedRangeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
