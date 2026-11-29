using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAnimalModelTypeJsonConverter : JsonConverter<EAnimalModelType>
{
	public override EAnimalModelType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAnimalModelType.Mesh;
		}
		return EAnimalModelTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAnimalModelType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
