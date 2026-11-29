using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetSpineAnimationJsonConverter : JsonConverter<ESetSpineAnimation>
{
	public override ESetSpineAnimation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetSpineAnimation.Play;
		}
		return ESetSpineAnimationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetSpineAnimation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
