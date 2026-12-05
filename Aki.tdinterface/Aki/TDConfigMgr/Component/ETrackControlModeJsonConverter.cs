using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETrackControlModeJsonConverter : JsonConverter<ETrackControlMode>
{
	public override ETrackControlMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrackControlMode.Sequence;
		}
		return ETrackControlModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrackControlMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
