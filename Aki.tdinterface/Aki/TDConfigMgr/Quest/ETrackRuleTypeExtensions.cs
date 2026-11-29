using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETrackRuleTypeExtensions
{
	public static string ToEnumString(this ETrackRuleType value)
	{
		return value switch
		{
			ETrackRuleType.FindLastMatchState => "FindLastMatchState", 
			ETrackRuleType.FindFirstNotMatchState => "FindFirstNotMatchState", 
			_ => value.ToString(), 
		};
	}

	public static ETrackRuleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrackRuleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrackRuleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrackRuleType.FindLastMatchState;
			return false;
		}
		if (!(name == "FindLastMatchState"))
		{
			if (name == "FindFirstNotMatchState")
			{
				value = ETrackRuleType.FindFirstNotMatchState;
				return true;
			}
			value = ETrackRuleType.FindLastMatchState;
			return false;
		}
		value = ETrackRuleType.FindLastMatchState;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FindLastMatchState", "FindFirstNotMatchState" };
	}

	public static ETrackRuleType[] GetValues()
	{
		return new ETrackRuleType[2]
		{
			ETrackRuleType.FindLastMatchState,
			ETrackRuleType.FindFirstNotMatchState
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FindLastMatchState", "FindFirstNotMatchState" };
	}
}
