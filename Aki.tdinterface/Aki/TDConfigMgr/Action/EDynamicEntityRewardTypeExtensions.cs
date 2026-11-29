using System;

namespace Aki.TDConfigMgr.Action;

public static class EDynamicEntityRewardTypeExtensions
{
	public static string ToEnumString(this EDynamicEntityRewardType value)
	{
		if (value == EDynamicEntityRewardType.Traffic)
		{
			return "Traffic";
		}
		return value.ToString();
	}

	public static EDynamicEntityRewardType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDynamicEntityRewardType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDynamicEntityRewardType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDynamicEntityRewardType.Traffic;
			return false;
		}
		if (name == "Traffic")
		{
			value = EDynamicEntityRewardType.Traffic;
			return true;
		}
		value = EDynamicEntityRewardType.Traffic;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Traffic" };
	}

	public static EDynamicEntityRewardType[] GetValues()
	{
		return new EDynamicEntityRewardType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Traffic" };
	}
}
