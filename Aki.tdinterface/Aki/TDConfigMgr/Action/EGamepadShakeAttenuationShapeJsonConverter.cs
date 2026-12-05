using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EGamepadShakeAttenuationShapeJsonConverter : JsonConverter<EGamepadShakeAttenuationShape>
{
	public override EGamepadShakeAttenuationShape Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGamepadShakeAttenuationShape.Sphere;
		}
		return EGamepadShakeAttenuationShapeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGamepadShakeAttenuationShape value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
