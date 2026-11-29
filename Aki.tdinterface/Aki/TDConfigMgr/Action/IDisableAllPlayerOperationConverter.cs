using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableAllPlayerOperationConverter : JsonConverter<IDisableAllPlayerOperation>
{
	public override IDisableAllPlayerOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableAllPlayerOperation.CreateFromSetValue(JsonSerializer.Deserialize<IDisableAllPlayerOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableAllPlayerOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
