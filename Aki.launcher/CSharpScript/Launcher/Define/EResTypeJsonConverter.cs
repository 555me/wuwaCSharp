using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Define;

public class EResTypeJsonConverter : JsonConverter<EResType>
{
	public override EResType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EResType.Launcher;
		}
		return EResTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EResType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
