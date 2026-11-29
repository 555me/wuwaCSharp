using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EFanGearTypeJsonConverter : JsonConverter<EFanGearType>
{
	public override EFanGearType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFanGearType.ReboundPlateGear;
		}
		return EFanGearTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFanGearType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
