using System;

namespace Aki.TDConfigMgr.Action;

public static class EDetectBattleConditionTypeExtensions
{
	public static string ToEnumString(this EDetectBattleConditionType value)
	{
		if (value == EDetectBattleConditionType.DetectBattleTag)
		{
			return "DetectBattleTag";
		}
		return value.ToString();
	}

	public static EDetectBattleConditionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDetectBattleConditionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDetectBattleConditionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDetectBattleConditionType.DetectBattleTag;
			return false;
		}
		if (name == "DetectBattleTag")
		{
			value = EDetectBattleConditionType.DetectBattleTag;
			return true;
		}
		value = EDetectBattleConditionType.DetectBattleTag;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DetectBattleTag" };
	}

	public static EDetectBattleConditionType[] GetValues()
	{
		return new EDetectBattleConditionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DetectBattleTag" };
	}
}
