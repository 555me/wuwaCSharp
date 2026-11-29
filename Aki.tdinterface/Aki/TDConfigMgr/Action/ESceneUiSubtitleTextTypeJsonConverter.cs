using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESceneUiSubtitleTextTypeJsonConverter : JsonConverter<ESceneUiSubtitleTextType>
{
	public override ESceneUiSubtitleTextType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneUiSubtitleTextType.Flow;
		}
		return ESceneUiSubtitleTextTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneUiSubtitleTextType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
