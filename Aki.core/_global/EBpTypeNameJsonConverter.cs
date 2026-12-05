using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class EBpTypeNameJsonConverter : JsonConverter<EBpTypeName>
{
	public override EBpTypeName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBpTypeName.DataTableUtil_C;
		}
		return EBpTypeNameExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBpTypeName value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
