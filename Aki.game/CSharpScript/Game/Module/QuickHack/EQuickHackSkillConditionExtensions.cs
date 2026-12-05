using System;

namespace CSharpScript.Game.Module.QuickHack;

public static class EQuickHackSkillConditionExtensions
{
	public static string ToEnumString(this EQuickHackSkillCondition value)
	{
		return value switch
		{
			EQuickHackSkillCondition.CheckTargetTypeMatch => "CheckTargetTypeMatch", 
			EQuickHackSkillCondition.CheckRamEnough => "CheckRamEnough", 
			EQuickHackSkillCondition.CheckUsageCountEnough => "CheckUsageCountEnough", 
			EQuickHackSkillCondition.CheckAnyMonsterTypeMatch => "CheckAnyMonsterTypeMatch", 
			EQuickHackSkillCondition.CheckAnySceneItemCanHack => "CheckAnySceneItemCanHack", 
			EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill => "CheckAnyTargetNotBeenUsedSkill", 
			_ => value.ToString(), 
		};
	}

	public static EQuickHackSkillCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQuickHackSkillCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQuickHackSkillCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQuickHackSkillCondition.CheckTargetTypeMatch;
			return false;
		}
		switch (name)
		{
		case "CheckTargetTypeMatch":
			value = EQuickHackSkillCondition.CheckTargetTypeMatch;
			return true;
		case "CheckRamEnough":
			value = EQuickHackSkillCondition.CheckRamEnough;
			return true;
		case "CheckUsageCountEnough":
			value = EQuickHackSkillCondition.CheckUsageCountEnough;
			return true;
		case "CheckAnyMonsterTypeMatch":
			value = EQuickHackSkillCondition.CheckAnyMonsterTypeMatch;
			return true;
		case "CheckAnySceneItemCanHack":
			value = EQuickHackSkillCondition.CheckAnySceneItemCanHack;
			return true;
		case "CheckAnyTargetNotBeenUsedSkill":
			value = EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill;
			return true;
		default:
			value = EQuickHackSkillCondition.CheckTargetTypeMatch;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "CheckTargetTypeMatch", "CheckRamEnough", "CheckUsageCountEnough", "CheckAnyMonsterTypeMatch", "CheckAnySceneItemCanHack", "CheckAnyTargetNotBeenUsedSkill" };
	}

	public static EQuickHackSkillCondition[] GetValues()
	{
		return new EQuickHackSkillCondition[6]
		{
			EQuickHackSkillCondition.CheckTargetTypeMatch,
			EQuickHackSkillCondition.CheckRamEnough,
			EQuickHackSkillCondition.CheckUsageCountEnough,
			EQuickHackSkillCondition.CheckAnyMonsterTypeMatch,
			EQuickHackSkillCondition.CheckAnySceneItemCanHack,
			EQuickHackSkillCondition.CheckAnyTargetNotBeenUsedSkill
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "CheckTargetTypeMatch", "CheckRamEnough", "CheckUsageCountEnough", "CheckAnyMonsterTypeMatch", "CheckAnySceneItemCanHack", "CheckAnyTargetNotBeenUsedSkill" };
	}
}
