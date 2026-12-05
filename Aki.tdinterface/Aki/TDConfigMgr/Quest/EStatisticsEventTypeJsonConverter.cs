using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EStatisticsEventTypeJsonConverter : JsonConverter<EStatisticsEventType>
{
	public override EStatisticsEventType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EStatisticsEventType.Collect;
		}
		return EStatisticsEventTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EStatisticsEventType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
