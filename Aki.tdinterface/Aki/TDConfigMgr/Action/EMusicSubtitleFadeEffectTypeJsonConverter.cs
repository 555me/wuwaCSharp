using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMusicSubtitleFadeEffectTypeJsonConverter : JsonConverter<EMusicSubtitleFadeEffectType>
{
	public override EMusicSubtitleFadeEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMusicSubtitleFadeEffectType.FadeInOut;
		}
		return EMusicSubtitleFadeEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMusicSubtitleFadeEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
