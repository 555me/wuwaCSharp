using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public static class EMatchThreeSkillSequenceExtensions
{
	public static string ToEnumString(this EMatchThreeSkillSequence value)
	{
		return value switch
		{
			EMatchThreeSkillSequence.Ultimate => "Get", 
			EMatchThreeSkillSequence.Small => "Get2", 
			_ => value.ToString(), 
		};
	}

	public static EMatchThreeSkillSequence FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMatchThreeSkillSequence 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMatchThreeSkillSequence value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMatchThreeSkillSequence.Ultimate;
			return false;
		}
		if (!(name == "Get"))
		{
			if (name == "Get2")
			{
				value = EMatchThreeSkillSequence.Small;
				return true;
			}
			value = EMatchThreeSkillSequence.Ultimate;
			return false;
		}
		value = EMatchThreeSkillSequence.Ultimate;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Get", "Get2" };
	}

	public static EMatchThreeSkillSequence[] GetValues()
	{
		return new EMatchThreeSkillSequence[2]
		{
			EMatchThreeSkillSequence.Ultimate,
			EMatchThreeSkillSequence.Small
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Ultimate", "Small" };
	}
}
