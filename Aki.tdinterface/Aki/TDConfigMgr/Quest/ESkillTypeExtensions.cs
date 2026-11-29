using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESkillTypeExtensions
{
	public static string ToEnumString(this ESkillType value)
	{
		return value switch
		{
			ESkillType.NormalSkill => "NormalSkill", 
			ESkillType.VisionSkill => "VisionSkill", 
			ESkillType.CharacterFightSkill => "CharacterFightSkill", 
			_ => value.ToString(), 
		};
	}

	public static ESkillType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESkillType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESkillType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESkillType.NormalSkill;
			return false;
		}
		switch (name)
		{
		case "NormalSkill":
			value = ESkillType.NormalSkill;
			return true;
		case "VisionSkill":
			value = ESkillType.VisionSkill;
			return true;
		case "CharacterFightSkill":
			value = ESkillType.CharacterFightSkill;
			return true;
		default:
			value = ESkillType.NormalSkill;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "NormalSkill", "VisionSkill", "CharacterFightSkill" };
	}

	public static ESkillType[] GetValues()
	{
		return new ESkillType[3]
		{
			ESkillType.NormalSkill,
			ESkillType.VisionSkill,
			ESkillType.CharacterFightSkill
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "NormalSkill", "VisionSkill", "CharacterFightSkill" };
	}
}
