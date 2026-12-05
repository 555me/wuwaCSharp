using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVisualNovelPerformanceTypeJsonConverter : JsonConverter<EVisualNovelPerformanceType>
{
	public override EVisualNovelPerformanceType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVisualNovelPerformanceType.Enter;
		}
		return EVisualNovelPerformanceTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVisualNovelPerformanceType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
