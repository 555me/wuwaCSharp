using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeInEffectScreenEffectConverter : JsonConverter<IFadeBackgroundFadeInEffectScreenEffect>
{
	public override IFadeBackgroundFadeInEffectScreenEffect? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundFadeInEffectScreenEffect.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundFadeInEffectScreenEffect_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeInEffectScreenEffect value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
