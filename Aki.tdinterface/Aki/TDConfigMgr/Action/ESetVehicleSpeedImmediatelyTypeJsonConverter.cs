using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetVehicleSpeedImmediatelyTypeJsonConverter : JsonConverter<ESetVehicleSpeedImmediatelyType>
{
	public override ESetVehicleSpeedImmediatelyType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetVehicleSpeedImmediatelyType.TotalSpeed;
		}
		return ESetVehicleSpeedImmediatelyTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetVehicleSpeedImmediatelyType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
