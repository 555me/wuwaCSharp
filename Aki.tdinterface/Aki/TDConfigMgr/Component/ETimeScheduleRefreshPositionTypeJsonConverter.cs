using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETimeScheduleRefreshPositionTypeJsonConverter : JsonConverter<ETimeScheduleRefreshPositionType>
{
	public override ETimeScheduleRefreshPositionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETimeScheduleRefreshPositionType.FixedPositions;
		}
		return ETimeScheduleRefreshPositionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETimeScheduleRefreshPositionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
