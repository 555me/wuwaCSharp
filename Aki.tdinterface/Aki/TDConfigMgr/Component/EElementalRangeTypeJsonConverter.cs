using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EElementalRangeTypeJsonConverter : JsonConverter<EElementalRangeType>
{
	public override EElementalRangeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EElementalRangeType.BaseShape;
		}
		return EElementalRangeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EElementalRangeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
