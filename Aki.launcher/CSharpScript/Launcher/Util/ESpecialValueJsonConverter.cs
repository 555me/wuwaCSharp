using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Util;

public class ESpecialValueJsonConverter : JsonConverter<ESpecialValue>
{
	public override ESpecialValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecialValue.Undefined;
		}
		return ESpecialValueExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecialValue value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
