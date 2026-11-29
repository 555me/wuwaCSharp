using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEnablePlayerAiControlConverter : JsonConverter<IEnablePlayerAiControl>
{
	public override IEnablePlayerAiControl? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEnablePlayerAiControl.CreateFromSetValue(JsonSerializer.Deserialize<IEnablePlayerAiControl_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEnablePlayerAiControl value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
