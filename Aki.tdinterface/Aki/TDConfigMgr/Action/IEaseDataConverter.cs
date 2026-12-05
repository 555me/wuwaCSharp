using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEaseDataConverter : JsonConverter<IEaseData>
{
	public override IEaseData? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEaseData.CreateFromSetValue(JsonSerializer.Deserialize<IEaseData_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEaseData value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
