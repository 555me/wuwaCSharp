using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class PosAConverter : JsonConverter<PosA>
{
	public override PosA? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return PosA.CreateFromSetValue(JsonSerializer.Deserialize<PosA_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, PosA value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
