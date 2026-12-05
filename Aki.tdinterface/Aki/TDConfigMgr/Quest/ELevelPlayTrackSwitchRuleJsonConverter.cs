using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ELevelPlayTrackSwitchRuleJsonConverter : JsonConverter<ELevelPlayTrackSwitchRule>
{
	public override ELevelPlayTrackSwitchRule Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELevelPlayTrackSwitchRule.SwitchByLevelPlayTrack;
		}
		return ELevelPlayTrackSwitchRuleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELevelPlayTrackSwitchRule value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
