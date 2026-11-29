using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class EComboTextColorJsonConverter : JsonConverter<EComboTextColor>
{
	public override EComboTextColor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EComboTextColor.Good;
		}
		return EComboTextColorExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EComboTextColor value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
