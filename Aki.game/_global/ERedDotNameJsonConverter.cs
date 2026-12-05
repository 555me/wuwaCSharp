using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class ERedDotNameJsonConverter : JsonConverter<ERedDotName>
{
	public override ERedDotName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERedDotName.Test;
		}
		return ERedDotNameExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERedDotName value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
