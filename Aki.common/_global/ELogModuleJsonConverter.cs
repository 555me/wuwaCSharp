using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class ELogModuleJsonConverter : JsonConverter<ELogModule>
{
	public override ELogModule Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELogModule.Engine;
		}
		return ELogModuleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELogModule value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
