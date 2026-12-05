using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVisualNovelOptionInteractionTypeJsonConverter : JsonConverter<EVisualNovelOptionInteractionType>
{
	public override EVisualNovelOptionInteractionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVisualNovelOptionInteractionType.HideAndAutoSelect;
		}
		return EVisualNovelOptionInteractionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVisualNovelOptionInteractionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
