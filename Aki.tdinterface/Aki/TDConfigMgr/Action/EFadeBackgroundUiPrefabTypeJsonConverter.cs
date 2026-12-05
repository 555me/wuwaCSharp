using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFadeBackgroundUiPrefabTypeJsonConverter : JsonConverter<EFadeBackgroundUiPrefabType>
{
	public override EFadeBackgroundUiPrefabType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
		}
		return EFadeBackgroundUiPrefabTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFadeBackgroundUiPrefabType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
