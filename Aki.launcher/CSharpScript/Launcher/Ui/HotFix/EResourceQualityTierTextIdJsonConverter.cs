using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Ui.HotFix;

public class EResourceQualityTierTextIdJsonConverter : JsonConverter<EResourceQualityTierTextId>
{
	public override EResourceQualityTierTextId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EResourceQualityTierTextId.Smooth;
		}
		return EResourceQualityTierTextIdExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EResourceQualityTierTextId value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
