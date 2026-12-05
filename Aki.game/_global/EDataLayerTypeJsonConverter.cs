using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class EDataLayerTypeJsonConverter : JsonConverter<EDataLayerType>
{
	public override EDataLayerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDataLayerType.Default;
		}
		return EDataLayerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDataLayerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
