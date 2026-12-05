using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEntityControlCameraModeJsonConverter : JsonConverter<EEntityControlCameraMode>
{
	public override EEntityControlCameraMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEntityControlCameraMode.UseSequenceCamera;
		}
		return EEntityControlCameraModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEntityControlCameraMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
