using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class CharacterFootEffectComponent_EFootstepTextureJsonConverter : JsonConverter<CharacterFootEffectComponent.EFootstepTexture>
{
	public override CharacterFootEffectComponent.EFootstepTexture Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
		}
		return CharacterFootEffectComponent_EFootstepTextureExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, CharacterFootEffectComponent.EFootstepTexture value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
