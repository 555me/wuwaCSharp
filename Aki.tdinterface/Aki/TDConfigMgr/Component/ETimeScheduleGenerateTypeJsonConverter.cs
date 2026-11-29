using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETimeScheduleGenerateTypeJsonConverter : JsonConverter<ETimeScheduleGenerateType>
{
	public override ETimeScheduleGenerateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETimeScheduleGenerateType.FixedIntervalRefresh;
		}
		return ETimeScheduleGenerateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETimeScheduleGenerateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
