using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableSceneInteractionOperationConverter : JsonConverter<IDisableSceneInteractionOperation>
{
	public override IDisableSceneInteractionOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableSceneInteractionOperation.CreateFromSetValue(JsonSerializer.Deserialize<IDisableSceneInteractionOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableSceneInteractionOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
