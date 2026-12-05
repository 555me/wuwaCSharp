using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Util;

public class EMetaTypeJsonConverter : JsonConverter<EMetaType>
{
	public override EMetaType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMetaType.Map;
		}
		return EMetaTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMetaType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
