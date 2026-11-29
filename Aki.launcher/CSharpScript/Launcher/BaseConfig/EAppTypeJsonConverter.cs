using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.BaseConfig;

public class EAppTypeJsonConverter : JsonConverter<EAppType>
{
	public override EAppType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAppType.DEVELOPMENT;
		}
		return EAppTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAppType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
