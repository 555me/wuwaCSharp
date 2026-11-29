using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EGamepadShakeAttenuationFunctionJsonConverter : JsonConverter<EGamepadShakeAttenuationFunction>
{
	public override EGamepadShakeAttenuationFunction Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGamepadShakeAttenuationFunction.Linear;
		}
		return EGamepadShakeAttenuationFunctionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGamepadShakeAttenuationFunction value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
