using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public static class EMatchThreeSkillSequenceEventExtensions
{
	public static string ToEnumString(this EMatchThreeSkillSequenceEvent value)
	{
		if (value == EMatchThreeSkillSequenceEvent.Up)
		{
			return "Up";
		}
		return value.ToString();
	}

	public static EMatchThreeSkillSequenceEvent FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMatchThreeSkillSequenceEvent 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMatchThreeSkillSequenceEvent value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMatchThreeSkillSequenceEvent.Up;
			return false;
		}
		if (name == "Up")
		{
			value = EMatchThreeSkillSequenceEvent.Up;
			return true;
		}
		value = EMatchThreeSkillSequenceEvent.Up;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Up" };
	}

	public static EMatchThreeSkillSequenceEvent[] GetValues()
	{
		return new EMatchThreeSkillSequenceEvent[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Up" };
	}
}
