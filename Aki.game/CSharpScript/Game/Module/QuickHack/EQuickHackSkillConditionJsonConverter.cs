using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.QuickHack;

public class EQuickHackSkillConditionJsonConverter : JsonConverter<EQuickHackSkillCondition>
{
	public override EQuickHackSkillCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EQuickHackSkillCondition.CheckTargetTypeMatch;
		}
		return EQuickHackSkillConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EQuickHackSkillCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
