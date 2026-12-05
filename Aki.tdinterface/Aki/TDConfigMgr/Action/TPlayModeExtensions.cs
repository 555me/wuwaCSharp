using System;

namespace Aki.TDConfigMgr.Action;

public static class TPlayModeExtensions
{
	public static string ToEnumString(this TPlayMode value)
	{
		return value switch
		{
			TPlayMode.direct => "direct", 
			TPlayMode.instant => "instant", 
			TPlayMode.loop => "loop", 
			TPlayMode.shortestPath => "shortestPath", 
			_ => value.ToString(), 
		};
	}

	public static TPlayMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 TPlayMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out TPlayMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = TPlayMode.direct;
			return false;
		}
		switch (name)
		{
		case "direct":
			value = TPlayMode.direct;
			return true;
		case "instant":
			value = TPlayMode.instant;
			return true;
		case "loop":
			value = TPlayMode.loop;
			return true;
		case "shortestPath":
			value = TPlayMode.shortestPath;
			return true;
		default:
			value = TPlayMode.direct;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "direct", "instant", "loop", "shortestPath" };
	}

	public static TPlayMode[] GetValues()
	{
		return new TPlayMode[4]
		{
			TPlayMode.direct,
			TPlayMode.instant,
			TPlayMode.loop,
			TPlayMode.shortestPath
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "direct", "instant", "loop", "shortestPath" };
	}
}
