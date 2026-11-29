using System;

namespace Aki.TDConfigMgr.Component;

public static class ERefreshRuleExtensions
{
	public static string ToEnumString(this ERefreshRule value)
	{
		return value switch
		{
			ERefreshRule.CD => "CD", 
			ERefreshRule.FixedDateTime => "FixedDateTime", 
			ERefreshRule.ProbabilityByTime => "ProbabilityByTime", 
			_ => value.ToString(), 
		};
	}

	public static ERefreshRule FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERefreshRule 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERefreshRule value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERefreshRule.CD;
			return false;
		}
		switch (name)
		{
		case "CD":
			value = ERefreshRule.CD;
			return true;
		case "FixedDateTime":
			value = ERefreshRule.FixedDateTime;
			return true;
		case "ProbabilityByTime":
			value = ERefreshRule.ProbabilityByTime;
			return true;
		default:
			value = ERefreshRule.CD;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "CD", "FixedDateTime", "ProbabilityByTime" };
	}

	public static ERefreshRule[] GetValues()
	{
		return new ERefreshRule[3]
		{
			ERefreshRule.CD,
			ERefreshRule.FixedDateTime,
			ERefreshRule.ProbabilityByTime
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "CD", "FixedDateTime", "ProbabilityByTime" };
	}
}
