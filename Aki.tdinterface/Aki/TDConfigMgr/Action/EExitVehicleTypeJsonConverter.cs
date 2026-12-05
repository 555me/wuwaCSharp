using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EExitVehicleTypeJsonConverter : JsonConverter<EExitVehicleType>
{
	public override EExitVehicleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExitVehicleType.Launch;
		}
		return EExitVehicleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExitVehicleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
