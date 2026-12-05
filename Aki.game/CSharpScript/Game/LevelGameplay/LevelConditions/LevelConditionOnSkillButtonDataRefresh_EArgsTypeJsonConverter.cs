using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnSkillButtonDataRefresh_EArgsTypeJsonConverter : JsonConverter<LevelConditionOnSkillButtonDataRefresh.EArgsType>
{
	public override LevelConditionOnSkillButtonDataRefresh.EArgsType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return LevelConditionOnSkillButtonDataRefresh.EArgsType.ActionType;
		}
		return LevelConditionOnSkillButtonDataRefresh_EArgsTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, LevelConditionOnSkillButtonDataRefresh.EArgsType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
