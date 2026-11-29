using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAdjustPlayerCameraJsonConverter : JsonConverter<EAdjustPlayerCamera>
{
	public override EAdjustPlayerCamera Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAdjustPlayerCamera.Basic;
		}
		return EAdjustPlayerCameraExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAdjustPlayerCamera value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
