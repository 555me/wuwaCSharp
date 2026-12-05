using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESceneUiSubtitleStyleTypeJsonConverter : JsonConverter<ESceneUiSubtitleStyleType>
{
	public override ESceneUiSubtitleStyleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
		}
		return ESceneUiSubtitleStyleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneUiSubtitleStyleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
