using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class FadeInScreenConverter : JsonConverter<FadeInScreen>
{
	public override FadeInScreen? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return FadeInScreen.CreateFromSetValue(JsonSerializer.Deserialize<FadeInScreen_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, FadeInScreen value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
