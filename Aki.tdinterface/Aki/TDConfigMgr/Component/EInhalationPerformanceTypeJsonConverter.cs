using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EInhalationPerformanceTypeJsonConverter : JsonConverter<EInhalationPerformanceType>
{
	public override EInhalationPerformanceType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInhalationPerformanceType.Role;
		}
		return EInhalationPerformanceTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInhalationPerformanceType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
