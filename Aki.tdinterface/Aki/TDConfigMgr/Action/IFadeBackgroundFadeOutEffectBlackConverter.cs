using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IFadeBackgroundFadeOutEffectBlackConverter : JsonConverter<IFadeBackgroundFadeOutEffectBlack>
{
	public override IFadeBackgroundFadeOutEffectBlack? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IFadeBackgroundFadeOutEffectBlack.CreateFromSetValue(JsonSerializer.Deserialize<IFadeBackgroundFadeOutEffectBlack_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IFadeBackgroundFadeOutEffectBlack value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
