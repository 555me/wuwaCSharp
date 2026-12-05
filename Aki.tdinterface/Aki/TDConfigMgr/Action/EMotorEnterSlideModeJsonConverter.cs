using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMotorEnterSlideModeJsonConverter : JsonConverter<EMotorEnterSlideMode>
{
	public override EMotorEnterSlideMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorEnterSlideMode.Jump;
		}
		return EMotorEnterSlideModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorEnterSlideMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
