using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeOutEffectConverter : JsonConverter<IFadeBackgroundFadeOutEffect>
{
	public override IFadeBackgroundFadeOutEffect? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundFadeOutEffect.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundFadeOutEffect_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeOutEffect value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
