using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IEnableSectionalUiConverter : JsonConverter<IEnableSectionalUi>
{
	public override IEnableSectionalUi? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IEnableSectionalUi.CreateFromSetValue(JsonSerializer.Deserialize<IEnableSectionalUi_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IEnableSectionalUi value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
