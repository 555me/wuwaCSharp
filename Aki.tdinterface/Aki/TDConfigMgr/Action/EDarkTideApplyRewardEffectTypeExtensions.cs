using System;

namespace Aki.TDConfigMgr.Action;

public static class EDarkTideApplyRewardEffectTypeExtensions
{
	public static string ToEnumString(this EDarkTideApplyRewardEffectType value)
	{
		if (value == EDarkTideApplyRewardEffectType.RefreshDyingCount)
		{
			return "RefreshDyingCount";
		}
		return value.ToString();
	}

	public static EDarkTideApplyRewardEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDarkTideApplyRewardEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDarkTideApplyRewardEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDarkTideApplyRewardEffectType.RefreshDyingCount;
			return false;
		}
		if (name == "RefreshDyingCount")
		{
			value = EDarkTideApplyRewardEffectType.RefreshDyingCount;
			return true;
		}
		value = EDarkTideApplyRewardEffectType.RefreshDyingCount;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RefreshDyingCount" };
	}

	public static EDarkTideApplyRewardEffectType[] GetValues()
	{
		return new EDarkTideApplyRewardEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RefreshDyingCount" };
	}
}
