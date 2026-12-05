using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableUiOperationConverter : JsonConverter<IDisableUiOperation>
{
	public override IDisableUiOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableUiOperation.CreateFromSetValue(JsonSerializer.Deserialize<IDisableUiOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableUiOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
