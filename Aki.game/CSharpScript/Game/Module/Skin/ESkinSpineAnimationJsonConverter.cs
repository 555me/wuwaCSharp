using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Skin;

public class ESkinSpineAnimationJsonConverter : JsonConverter<ESkinSpineAnimation>
{
	public override ESkinSpineAnimation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESkinSpineAnimation.Idle;
		}
		return ESkinSpineAnimationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESkinSpineAnimation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
