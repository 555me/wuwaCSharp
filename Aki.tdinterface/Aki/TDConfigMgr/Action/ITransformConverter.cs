using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ITransformConverter : JsonConverter<ITransform>
{
	public override ITransform? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return ITransform.CreateFromSetValue(JsonSerializer.Deserialize<ITransform_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, ITransform value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
