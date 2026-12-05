using System;

namespace Aki.TDConfigMgr.Component;

public static class EExploreSkillSearchTargetCfgExtensions
{
	public static string ToEnumString(this EExploreSkillSearchTargetCfg value)
	{
		return value switch
		{
			EExploreSkillSearchTargetCfg.AngleWeight => "AngleWeight", 
			EExploreSkillSearchTargetCfg.EnterScreenWeight => "EnterScreenWeight", 
			_ => value.ToString(), 
		};
	}

	public static EExploreSkillSearchTargetCfg FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExploreSkillSearchTargetCfg 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExploreSkillSearchTargetCfg value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExploreSkillSearchTargetCfg.AngleWeight;
			return false;
		}
		if (!(name == "AngleWeight"))
		{
			if (name == "EnterScreenWeight")
			{
				value = EExploreSkillSearchTargetCfg.EnterScreenWeight;
				return true;
			}
			value = EExploreSkillSearchTargetCfg.AngleWeight;
			return false;
		}
		value = EExploreSkillSearchTargetCfg.AngleWeight;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AngleWeight", "EnterScreenWeight" };
	}

	public static EExploreSkillSearchTargetCfg[] GetValues()
	{
		return new EExploreSkillSearchTargetCfg[2]
		{
			EExploreSkillSearchTargetCfg.AngleWeight,
			EExploreSkillSearchTargetCfg.EnterScreenWeight
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AngleWeight", "EnterScreenWeight" };
	}
}
