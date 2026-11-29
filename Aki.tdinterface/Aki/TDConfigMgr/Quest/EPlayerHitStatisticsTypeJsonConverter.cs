using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EPlayerHitStatisticsTypeJsonConverter : JsonConverter<EPlayerHitStatisticsType>
{
	public override EPlayerHitStatisticsType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerHitStatisticsType.HitCount;
		}
		return EPlayerHitStatisticsTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerHitStatisticsType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
