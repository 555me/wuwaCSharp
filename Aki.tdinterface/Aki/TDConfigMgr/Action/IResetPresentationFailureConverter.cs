using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IResetPresentationFailureConverter : JsonConverter<IResetPresentationFailure>
{
	public override IResetPresentationFailure? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IResetPresentationFailure.CreateFromSetValue(JsonSerializer.Deserialize<IResetPresentationFailure_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IResetPresentationFailure value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
