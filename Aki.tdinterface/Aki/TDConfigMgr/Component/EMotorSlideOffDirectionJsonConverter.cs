using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMotorSlideOffDirectionJsonConverter : JsonConverter<EMotorSlideOffDirection>
{
	public override EMotorSlideOffDirection Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorSlideOffDirection.Left;
		}
		return EMotorSlideOffDirectionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorSlideOffDirection value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
