using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVisualNovelBlackScreenTypeJsonConverter : JsonConverter<EVisualNovelBlackScreenType>
{
	public override EVisualNovelBlackScreenType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVisualNovelBlackScreenType.Black;
		}
		return EVisualNovelBlackScreenTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVisualNovelBlackScreenType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
