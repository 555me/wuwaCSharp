using System;

namespace Aki.TDConfigMgr.Action;

public static class EExploreStateTypeExtensions
{
	public static string ToEnumString(this EExploreStateType value)
	{
		if (value == EExploreStateType.TeleControl)
		{
			return "TeleControl";
		}
		return value.ToString();
	}

	public static EExploreStateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExploreStateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExploreStateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExploreStateType.TeleControl;
			return false;
		}
		if (name == "TeleControl")
		{
			value = EExploreStateType.TeleControl;
			return true;
		}
		value = EExploreStateType.TeleControl;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TeleControl" };
	}

	public static EExploreStateType[] GetValues()
	{
		return new EExploreStateType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TeleControl" };
	}
}
