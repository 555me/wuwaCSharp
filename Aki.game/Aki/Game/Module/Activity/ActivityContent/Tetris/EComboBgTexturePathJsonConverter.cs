using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class EComboBgTexturePathJsonConverter : JsonConverter<EComboBgTexturePath>
{
	public override EComboBgTexturePath Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EComboBgTexturePath.Good;
		}
		return EComboBgTexturePathExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EComboBgTexturePath value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
