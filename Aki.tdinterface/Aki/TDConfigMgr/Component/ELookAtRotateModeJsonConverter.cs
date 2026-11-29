using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ELookAtRotateModeJsonConverter : JsonConverter<ELookAtRotateMode>
{
	public override ELookAtRotateMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELookAtRotateMode.KeepInitialPitchRoll;
		}
		return ELookAtRotateModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELookAtRotateMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
