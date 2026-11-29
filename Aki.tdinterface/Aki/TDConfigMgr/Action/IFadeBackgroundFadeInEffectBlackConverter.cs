using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeInEffectBlackConverter : JsonConverter<IFadeBackgroundFadeInEffectBlack>
{
	public override IFadeBackgroundFadeInEffectBlack? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundFadeInEffectBlack.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundFadeInEffectBlack_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeInEffectBlack value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
