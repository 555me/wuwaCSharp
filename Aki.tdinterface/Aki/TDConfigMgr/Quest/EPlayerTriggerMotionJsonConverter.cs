using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EPlayerTriggerMotionJsonConverter : JsonConverter<EPlayerTriggerMotion>
{
	public override EPlayerTriggerMotion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerTriggerMotion.GroundSprint;
		}
		return EPlayerTriggerMotionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerTriggerMotion value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
