using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMp4GamepadShakeCurveJsonConverter : JsonConverter<EMp4GamepadShakeCurve>
{
	public override EMp4GamepadShakeCurve Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMp4GamepadShakeCurve.Linear;
		}
		return EMp4GamepadShakeCurveExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMp4GamepadShakeCurve value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
