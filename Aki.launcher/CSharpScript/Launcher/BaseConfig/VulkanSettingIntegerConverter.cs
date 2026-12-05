using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.BaseConfig;

public class VulkanSettingIntegerConverter : JsonConverter<int?>
{
	public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.String)
		{
			string text = reader.GetString();
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			char c = text[0];
			bool flag = ((c == '+' || c == '-') ? true : false);
			for (int i = (flag ? 1 : 0); i < text.Length; i++)
			{
				if (text[i] < '0' || text[i] > '9')
				{
					return null;
				}
			}
			if (!int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var result))
			{
				return null;
			}
			return result;
		}
		if (reader.TokenType == JsonTokenType.Number && reader.TryGetDouble(out var value) && value >= -2147483648.0 && value <= 2147483647.0 && value == Math.Truncate(value))
		{
			return (int)value;
		}
		reader.Skip();
		return null;
	}

	public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
	{
		if (value.HasValue)
		{
			writer.WriteNumberValue(value.Value);
		}
		else
		{
			writer.WriteNullValue();
		}
	}
}
