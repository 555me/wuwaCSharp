using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMainCharacterSkinJsonConverter : JsonConverter<EMainCharacterSkin>
{
	public override EMainCharacterSkin Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMainCharacterSkin.Uniform;
		}
		return EMainCharacterSkinExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMainCharacterSkin value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
