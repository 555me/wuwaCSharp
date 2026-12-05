using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class ESpineAnimationJsonConverter : JsonConverter<ESpineAnimation>
{
	public override ESpineAnimation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpineAnimation.Die;
		}
		return ESpineAnimationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpineAnimation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
