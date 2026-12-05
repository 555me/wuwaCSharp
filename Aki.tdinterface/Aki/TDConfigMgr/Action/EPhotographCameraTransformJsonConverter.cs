using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPhotographCameraTransformJsonConverter : JsonConverter<EPhotographCameraTransform>
{
	public override EPhotographCameraTransform Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPhotographCameraTransform.Absolute;
		}
		return EPhotographCameraTransformExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPhotographCameraTransform value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
