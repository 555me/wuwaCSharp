using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETargetVehicleJsonConverter : JsonConverter<ETargetVehicle>
{
	public override ETargetVehicle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETargetVehicle.Current;
		}
		return ETargetVehicleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETargetVehicle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
