using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETimeScheduleNpcSourceTypeJsonConverter : JsonConverter<ETimeScheduleNpcSourceType>
{
	public override ETimeScheduleNpcSourceType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETimeScheduleNpcSourceType.EntityTemplate;
		}
		return ETimeScheduleNpcSourceTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETimeScheduleNpcSourceType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
