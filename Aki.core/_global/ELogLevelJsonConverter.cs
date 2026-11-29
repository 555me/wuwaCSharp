using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class ELogLevelJsonConverter : JsonConverter<ELogLevel>
{
	public override ELogLevel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELogLevel.Error;
		}
		return ELogLevelExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELogLevel value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
