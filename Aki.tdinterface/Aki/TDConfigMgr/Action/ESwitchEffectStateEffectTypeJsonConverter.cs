using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESwitchEffectStateEffectTypeJsonConverter : JsonConverter<ESwitchEffectStateEffectType>
{
	public override ESwitchEffectStateEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESwitchEffectStateEffectType.ScreenEffect;
		}
		return ESwitchEffectStateEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESwitchEffectStateEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
