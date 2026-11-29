using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFontSizeJsonConverter : JsonConverter<EFontSize>
{
	public override EFontSize Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFontSize.Small;
		}
		return EFontSizeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFontSize value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
