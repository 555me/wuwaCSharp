using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETrampleTipTypeJsonConverter : JsonConverter<ETrampleTipType>
{
	public override ETrampleTipType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrampleTipType.CountDownTextTip;
		}
		return ETrampleTipTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrampleTipType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
