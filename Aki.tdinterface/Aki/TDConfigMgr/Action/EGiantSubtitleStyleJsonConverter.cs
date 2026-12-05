using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EGiantSubtitleStyleJsonConverter : JsonConverter<EGiantSubtitleStyle>
{
	public override EGiantSubtitleStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGiantSubtitleStyle.Neutral;
		}
		return EGiantSubtitleStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGiantSubtitleStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
