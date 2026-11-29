using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFadeBackgroundTypeJsonConverter : JsonConverter<EFadeBackgroundType>
{
	public override EFadeBackgroundType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFadeBackgroundType.Spine;
		}
		return EFadeBackgroundTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFadeBackgroundType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
