using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EControllerTypeJsonConverter : JsonConverter<EControllerType>
{
	public override EControllerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EControllerType.FreeAngle;
		}
		return EControllerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EControllerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
