using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Define;

public class EResFileJsonConverter : JsonConverter<EResFile>
{
	public override EResFile Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EResFile.PAK;
		}
		return EResFileExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EResFile value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
