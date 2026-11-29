using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Ui.HotFix;

public class EResourceQualityTierLabelJsonConverter : JsonConverter<EResourceQualityTierLabel>
{
	public override EResourceQualityTierLabel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EResourceQualityTierLabel.Smooth;
		}
		return EResourceQualityTierLabelExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EResourceQualityTierLabel value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
