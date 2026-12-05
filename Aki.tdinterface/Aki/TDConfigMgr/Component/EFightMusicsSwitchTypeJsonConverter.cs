using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EFightMusicsSwitchTypeJsonConverter : JsonConverter<EFightMusicsSwitchType>
{
	public override EFightMusicsSwitchType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFightMusicsSwitchType.SwitchByTag;
		}
		return EFightMusicsSwitchTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFightMusicsSwitchType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
