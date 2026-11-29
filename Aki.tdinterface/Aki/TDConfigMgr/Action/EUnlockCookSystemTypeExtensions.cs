using System;

namespace Aki.TDConfigMgr.Action;

public static class EUnlockCookSystemTypeExtensions
{
	public static string ToEnumString(this EUnlockCookSystemType value)
	{
		if (value == EUnlockCookSystemType.UnlockCookBook)
		{
			return "UnlockCookBook";
		}
		return value.ToString();
	}

	public static EUnlockCookSystemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EUnlockCookSystemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EUnlockCookSystemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EUnlockCookSystemType.UnlockCookBook;
			return false;
		}
		if (name == "UnlockCookBook")
		{
			value = EUnlockCookSystemType.UnlockCookBook;
			return true;
		}
		value = EUnlockCookSystemType.UnlockCookBook;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "UnlockCookBook" };
	}

	public static EUnlockCookSystemType[] GetValues()
	{
		return new EUnlockCookSystemType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "UnlockCookBook" };
	}
}
