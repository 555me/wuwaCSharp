using System;

namespace Aki.TDConfigMgr.Action;

public static class EAvgRoleAnimationTypeExtensions
{
	public static string ToEnumString(this EAvgRoleAnimationType value)
	{
		return value switch
		{
			EAvgRoleAnimationType.Idle => "Idle", 
			EAvgRoleAnimationType.Victory => "Victory", 
			EAvgRoleAnimationType.TouchFeedback => "TouchFeedback", 
			EAvgRoleAnimationType.Skill => "Skill", 
			EAvgRoleAnimationType.HumanToBall => "HumanToBall", 
			EAvgRoleAnimationType.BallToHuman => "BallToHuman", 
			EAvgRoleAnimationType.AvgPlaySkill => "AvgPlaySkill", 
			_ => value.ToString(), 
		};
	}

	public static EAvgRoleAnimationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAvgRoleAnimationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAvgRoleAnimationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAvgRoleAnimationType.Idle;
			return false;
		}
		switch (name)
		{
		case "Idle":
			value = EAvgRoleAnimationType.Idle;
			return true;
		case "Victory":
			value = EAvgRoleAnimationType.Victory;
			return true;
		case "TouchFeedback":
			value = EAvgRoleAnimationType.TouchFeedback;
			return true;
		case "Skill":
			value = EAvgRoleAnimationType.Skill;
			return true;
		case "HumanToBall":
			value = EAvgRoleAnimationType.HumanToBall;
			return true;
		case "BallToHuman":
			value = EAvgRoleAnimationType.BallToHuman;
			return true;
		case "AvgPlaySkill":
			value = EAvgRoleAnimationType.AvgPlaySkill;
			return true;
		default:
			value = EAvgRoleAnimationType.Idle;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "Idle", "Victory", "TouchFeedback", "Skill", "HumanToBall", "BallToHuman", "AvgPlaySkill" };
	}

	public static EAvgRoleAnimationType[] GetValues()
	{
		return new EAvgRoleAnimationType[7]
		{
			EAvgRoleAnimationType.Idle,
			EAvgRoleAnimationType.Victory,
			EAvgRoleAnimationType.TouchFeedback,
			EAvgRoleAnimationType.Skill,
			EAvgRoleAnimationType.HumanToBall,
			EAvgRoleAnimationType.BallToHuman,
			EAvgRoleAnimationType.AvgPlaySkill
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "Idle", "Victory", "TouchFeedback", "Skill", "HumanToBall", "BallToHuman", "AvgPlaySkill" };
	}
}
