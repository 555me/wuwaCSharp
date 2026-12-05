using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeOutEffectScreenEffectConverter : JsonConverter<IFadeBackgroundFadeOutEffectScreenEffect>
{
	public override IFadeBackgroundFadeOutEffectScreenEffect? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundFadeOutEffectScreenEffect.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundFadeOutEffectScreenEffect_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeOutEffectScreenEffect value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
