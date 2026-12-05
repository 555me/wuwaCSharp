using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EQteTypeJsonConverter : JsonConverter<EQteType>
{
	public override EQteType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EQteType.SingleBtn;
		}
		return EQteTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EQteType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
