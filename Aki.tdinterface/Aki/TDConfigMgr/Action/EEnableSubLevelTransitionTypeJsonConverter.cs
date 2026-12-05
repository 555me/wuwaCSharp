using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEnableSubLevelTransitionTypeJsonConverter : JsonConverter<EEnableSubLevelTransitionType>
{
	public override EEnableSubLevelTransitionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEnableSubLevelTransitionType.SceneCapture;
		}
		return EEnableSubLevelTransitionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEnableSubLevelTransitionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
