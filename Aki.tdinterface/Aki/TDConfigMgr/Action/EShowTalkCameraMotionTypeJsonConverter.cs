using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EShowTalkCameraMotionTypeJsonConverter : JsonConverter<EShowTalkCameraMotionType>
{
	public override EShowTalkCameraMotionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EShowTalkCameraMotionType.Preset;
		}
		return EShowTalkCameraMotionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EShowTalkCameraMotionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
