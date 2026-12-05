using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class FadeOutScreenConverter : JsonConverter<FadeOutScreen>
{
	public override FadeOutScreen? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return FadeOutScreen.CreateFromSetValue(JsonSerializer.Deserialize<FadeOutScreen_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, FadeOutScreen value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
