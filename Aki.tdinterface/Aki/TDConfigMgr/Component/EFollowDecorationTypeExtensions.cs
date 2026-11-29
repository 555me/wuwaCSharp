using System;

namespace Aki.TDConfigMgr.Component;

public static class EFollowDecorationTypeExtensions
{
	public static string ToEnumString(this EFollowDecorationType value)
	{
		if (value == EFollowDecorationType.Chair)
		{
			return "Chair";
		}
		return value.ToString();
	}

	public static EFollowDecorationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFollowDecorationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFollowDecorationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFollowDecorationType.Chair;
			return false;
		}
		if (name == "Chair")
		{
			value = EFollowDecorationType.Chair;
			return true;
		}
		value = EFollowDecorationType.Chair;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Chair" };
	}

	public static EFollowDecorationType[] GetValues()
	{
		return new EFollowDecorationType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Chair" };
	}
}
