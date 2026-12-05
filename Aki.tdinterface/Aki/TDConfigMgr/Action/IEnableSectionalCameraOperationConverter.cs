using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEnableSectionalCameraOperationConverter : JsonConverter<IEnableSectionalCameraOperation>
{
	public override IEnableSectionalCameraOperation? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEnableSectionalCameraOperation.CreateFromSetValue(JsonSerializer.Deserialize<IEnableSectionalCameraOperation_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEnableSectionalCameraOperation value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
