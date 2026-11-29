using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFadeBackgroundFadeInEffectTypeJsonConverter : JsonConverter<EFadeBackgroundFadeInEffectType>
{
	public override EFadeBackgroundFadeInEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFadeBackgroundFadeInEffectType.Black;
		}
		return EFadeBackgroundFadeInEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFadeBackgroundFadeInEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
