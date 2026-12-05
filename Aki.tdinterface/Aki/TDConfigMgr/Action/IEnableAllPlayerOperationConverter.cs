using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEnableAllPlayerOperationConverter : JsonConverter<IEnableAllPlayerOperation>
{
	public override IEnableAllPlayerOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEnableAllPlayerOperation.CreateFromSetValue(JsonSerializer.Deserialize<IEnableAllPlayerOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEnableAllPlayerOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
