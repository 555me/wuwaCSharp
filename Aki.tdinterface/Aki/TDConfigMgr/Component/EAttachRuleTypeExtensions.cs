using System;

namespace Aki.TDConfigMgr.Component;

public static class EAttachRuleTypeExtensions
{
	public static string ToEnumString(this EAttachRuleType value)
	{
		return value switch
		{
			EAttachRuleType.Relatively => "Relatively", 
			EAttachRuleType.Absolute => "Absolute", 
			EAttachRuleType.AlignTarget => "AlignTarget", 
			EAttachRuleType.SpecialRuleSwordRail => "SpecialRuleSwordRail", 
			_ => value.ToString(), 
		};
	}

	public static EAttachRuleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAttachRuleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAttachRuleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAttachRuleType.Relatively;
			return false;
		}
		switch (name)
		{
		case "Relatively":
			value = EAttachRuleType.Relatively;
			return true;
		case "Absolute":
			value = EAttachRuleType.Absolute;
			return true;
		case "AlignTarget":
			value = EAttachRuleType.AlignTarget;
			return true;
		case "SpecialRuleSwordRail":
			value = EAttachRuleType.SpecialRuleSwordRail;
			return true;
		default:
			value = EAttachRuleType.Relatively;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Relatively", "Absolute", "AlignTarget", "SpecialRuleSwordRail" };
	}

	public static EAttachRuleType[] GetValues()
	{
		return new EAttachRuleType[4]
		{
			EAttachRuleType.Relatively,
			EAttachRuleType.Absolute,
			EAttachRuleType.AlignTarget,
			EAttachRuleType.SpecialRuleSwordRail
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Relatively", "Absolute", "AlignTarget", "SpecialRuleSwordRail" };
	}
}
