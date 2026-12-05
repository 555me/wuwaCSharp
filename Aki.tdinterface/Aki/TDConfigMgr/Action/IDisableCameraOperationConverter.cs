using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableCameraOperationConverter : JsonConverter<IDisableCameraOperation>
{
	public override IDisableCameraOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableCameraOperation.CreateFromSetValue(JsonSerializer.Deserialize<IDisableCameraOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableCameraOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
