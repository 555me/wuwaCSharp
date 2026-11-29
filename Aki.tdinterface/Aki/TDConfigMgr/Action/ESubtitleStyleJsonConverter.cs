using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESubtitleStyleJsonConverter : JsonConverter<ESubtitleStyle>
{
	public override ESubtitleStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESubtitleStyle.LevelA;
		}
		return ESubtitleStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESubtitleStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
