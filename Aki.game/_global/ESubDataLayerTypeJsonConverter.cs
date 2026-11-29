using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class ESubDataLayerTypeJsonConverter : JsonConverter<ESubDataLayerType>
{
	public override ESubDataLayerType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESubDataLayerType.Default;
		}
		return ESubDataLayerTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESubDataLayerType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
