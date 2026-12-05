using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EGamepadShakeTypeJsonConverter : JsonConverter<EGamepadShakeType>
{
	public override EGamepadShakeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGamepadShakeType.Onetime;
		}
		return EGamepadShakeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGamepadShakeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
