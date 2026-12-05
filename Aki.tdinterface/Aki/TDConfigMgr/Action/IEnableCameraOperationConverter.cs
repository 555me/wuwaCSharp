using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEnableCameraOperationConverter : JsonConverter<IEnableCameraOperation>
{
	public override IEnableCameraOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEnableCameraOperation.CreateFromSetValue(JsonSerializer.Deserialize<IEnableCameraOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEnableCameraOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
