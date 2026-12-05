using System;

namespace Aki.TDConfigMgr.Action;

public static class EDarkTideHpPotionRecoverTypeExtensions
{
	public static string ToEnumString(this EDarkTideHpPotionRecoverType value)
	{
		if (value == EDarkTideHpPotionRecoverType.RefillFull)
		{
			return "RefillFull";
		}
		return value.ToString();
	}

	public static EDarkTideHpPotionRecoverType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDarkTideHpPotionRecoverType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDarkTideHpPotionRecoverType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDarkTideHpPotionRecoverType.RefillFull;
			return false;
		}
		if (name == "RefillFull")
		{
			value = EDarkTideHpPotionRecoverType.RefillFull;
			return true;
		}
		value = EDarkTideHpPotionRecoverType.RefillFull;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RefillFull" };
	}

	public static EDarkTideHpPotionRecoverType[] GetValues()
	{
		return new EDarkTideHpPotionRecoverType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RefillFull" };
	}
}
