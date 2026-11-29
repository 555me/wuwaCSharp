using System;

namespace Aki.TDConfigMgr.Action;

public static class ESwitchDataLayersTransitionTypeExtensions
{
	public static string ToEnumString(this ESwitchDataLayersTransitionType value)
	{
		if (value == ESwitchDataLayersTransitionType.Sequence)
		{
			return "Sequence";
		}
		return value.ToString();
	}

	public static ESwitchDataLayersTransitionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESwitchDataLayersTransitionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESwitchDataLayersTransitionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESwitchDataLayersTransitionType.Sequence;
			return false;
		}
		if (name == "Sequence")
		{
			value = ESwitchDataLayersTransitionType.Sequence;
			return true;
		}
		value = ESwitchDataLayersTransitionType.Sequence;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Sequence" };
	}

	public static ESwitchDataLayersTransitionType[] GetValues()
	{
		return new ESwitchDataLayersTransitionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Sequence" };
	}
}
