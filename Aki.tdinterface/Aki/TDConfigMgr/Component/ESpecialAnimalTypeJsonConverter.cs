using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESpecialAnimalTypeJsonConverter : JsonConverter<ESpecialAnimalType>
{
	public override ESpecialAnimalType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecialAnimalType.CollectAnimal;
		}
		return ESpecialAnimalTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecialAnimalType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
