using System;

namespace Aki.TDConfigMgr.Action;

public static class ESyncOpenSystemBoardFinishTimingExtensions
{
	public static string ToEnumString(this ESyncOpenSystemBoardFinishTiming value)
	{
		if (value == ESyncOpenSystemBoardFinishTiming.OpenFinished)
		{
			return "OpenFinished";
		}
		return value.ToString();
	}

	public static ESyncOpenSystemBoardFinishTiming FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESyncOpenSystemBoardFinishTiming 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESyncOpenSystemBoardFinishTiming value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESyncOpenSystemBoardFinishTiming.OpenFinished;
			return false;
		}
		if (name == "OpenFinished")
		{
			value = ESyncOpenSystemBoardFinishTiming.OpenFinished;
			return true;
		}
		value = ESyncOpenSystemBoardFinishTiming.OpenFinished;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "OpenFinished" };
	}

	public static ESyncOpenSystemBoardFinishTiming[] GetValues()
	{
		return new ESyncOpenSystemBoardFinishTiming[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "OpenFinished" };
	}
}
