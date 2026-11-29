using System;

namespace Aki.TDConfigMgr.Quest;

public static class EBindingProgressTypeExtensions
{
	public static string ToEnumString(this EBindingProgressType value)
	{
		if (value == EBindingProgressType.PlayerHavingItemCount)
		{
			return "PlayerHavingItemCount";
		}
		return value.ToString();
	}

	public static EBindingProgressType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBindingProgressType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBindingProgressType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBindingProgressType.PlayerHavingItemCount;
			return false;
		}
		if (name == "PlayerHavingItemCount")
		{
			value = EBindingProgressType.PlayerHavingItemCount;
			return true;
		}
		value = EBindingProgressType.PlayerHavingItemCount;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "PlayerHavingItemCount" };
	}

	public static EBindingProgressType[] GetValues()
	{
		return new EBindingProgressType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "PlayerHavingItemCount" };
	}
}
