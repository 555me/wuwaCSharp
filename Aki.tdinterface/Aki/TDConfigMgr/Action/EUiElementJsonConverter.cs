using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EUiElementJsonConverter : JsonConverter<EUiElement>
{
	public override EUiElement Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EUiElement.Guide;
		}
		return EUiElementExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EUiElement value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
