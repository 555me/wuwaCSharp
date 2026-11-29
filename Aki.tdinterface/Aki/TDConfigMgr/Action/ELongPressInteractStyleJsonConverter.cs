using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELongPressInteractStyleJsonConverter : JsonConverter<ELongPressInteractStyle>
{
	public override ELongPressInteractStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELongPressInteractStyle.Default;
		}
		return ELongPressInteractStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELongPressInteractStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
