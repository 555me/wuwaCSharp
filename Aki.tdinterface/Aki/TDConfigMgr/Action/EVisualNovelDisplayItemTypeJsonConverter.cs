using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVisualNovelDisplayItemTypeJsonConverter : JsonConverter<EVisualNovelDisplayItemType>
{
	public override EVisualNovelDisplayItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVisualNovelDisplayItemType.Image;
		}
		return EVisualNovelDisplayItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVisualNovelDisplayItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
