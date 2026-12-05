using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEnableUiOperationConverter : JsonConverter<IEnableUiOperation>
{
	public override IEnableUiOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEnableUiOperation.CreateFromSetValue(JsonSerializer.Deserialize<IEnableUiOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEnableUiOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
