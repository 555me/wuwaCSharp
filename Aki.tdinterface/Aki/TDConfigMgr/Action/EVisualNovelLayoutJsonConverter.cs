using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVisualNovelLayoutJsonConverter : JsonConverter<EVisualNovelLayout>
{
	public override EVisualNovelLayout Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVisualNovelLayout.Portrait;
		}
		return EVisualNovelLayoutExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVisualNovelLayout value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
