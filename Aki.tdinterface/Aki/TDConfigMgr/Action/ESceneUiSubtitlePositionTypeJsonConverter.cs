using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESceneUiSubtitlePositionTypeJsonConverter : JsonConverter<ESceneUiSubtitlePositionType>
{
	public override ESceneUiSubtitlePositionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESceneUiSubtitlePositionType.Position;
		}
		return ESceneUiSubtitlePositionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESceneUiSubtitlePositionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
