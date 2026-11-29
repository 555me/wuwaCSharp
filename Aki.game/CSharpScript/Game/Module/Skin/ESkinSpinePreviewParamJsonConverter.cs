using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Skin;

public class ESkinSpinePreviewParamJsonConverter : JsonConverter<ESkinSpinePreviewParam>
{
	public override ESkinSpinePreviewParam Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESkinSpinePreviewParam.ReboundTime;
		}
		return ESkinSpinePreviewParamExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESkinSpinePreviewParam value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
