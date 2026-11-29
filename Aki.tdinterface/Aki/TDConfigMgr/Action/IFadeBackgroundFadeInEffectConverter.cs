using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeInEffectConverter : JsonConverter<IFadeBackgroundFadeInEffect>
{
	public override IFadeBackgroundFadeInEffect? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundFadeInEffect.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundFadeInEffect_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeInEffect value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
