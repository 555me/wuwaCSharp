using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableModulePlayerOperationConverter : JsonConverter<IDisableModulePlayerOperation>
{
	public override IDisableModulePlayerOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableModulePlayerOperation.CreateFromSetValue(JsonSerializer.Deserialize<IDisableModulePlayerOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableModulePlayerOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
