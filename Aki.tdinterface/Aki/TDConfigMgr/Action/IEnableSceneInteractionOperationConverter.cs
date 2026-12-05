using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEnableSceneInteractionOperationConverter : JsonConverter<IEnableSceneInteractionOperation>
{
	public override IEnableSceneInteractionOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEnableSceneInteractionOperation.CreateFromSetValue(JsonSerializer.Deserialize<IEnableSceneInteractionOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEnableSceneInteractionOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
