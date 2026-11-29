using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IResetPosByResetPointConverter : JsonConverter<IResetPosByResetPoint>
{
	public override IResetPosByResetPoint? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IResetPosByResetPoint.CreateFromSetValue(JsonSerializer.Deserialize<IResetPosByResetPoint_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IResetPosByResetPoint value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
