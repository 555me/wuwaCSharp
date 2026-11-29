using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECurveControlTypeJsonConverter : JsonConverter<ECurveControlType>
{
	public override ECurveControlType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECurveControlType.ChargeSlash;
		}
		return ECurveControlTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECurveControlType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
