using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class EComboTexturePathJsonConverter : JsonConverter<EComboTexturePath>
{
	public override EComboTexturePath Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EComboTexturePath.Good;
		}
		return EComboTexturePathExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EComboTexturePath value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
