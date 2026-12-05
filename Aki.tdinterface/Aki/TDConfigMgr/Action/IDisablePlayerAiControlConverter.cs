using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisablePlayerAiControlConverter : JsonConverter<IDisablePlayerAiControl>
{
	public override IDisablePlayerAiControl? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisablePlayerAiControl.CreateFromSetValue(JsonSerializer.Deserialize<IDisablePlayerAiControl_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisablePlayerAiControl value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
