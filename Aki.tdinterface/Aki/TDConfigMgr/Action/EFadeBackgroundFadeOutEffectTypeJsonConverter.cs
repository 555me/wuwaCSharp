using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFadeBackgroundFadeOutEffectTypeJsonConverter : JsonConverter<EFadeBackgroundFadeOutEffectType>
{
	public override EFadeBackgroundFadeOutEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFadeBackgroundFadeOutEffectType.Black;
		}
		return EFadeBackgroundFadeOutEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFadeBackgroundFadeOutEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
