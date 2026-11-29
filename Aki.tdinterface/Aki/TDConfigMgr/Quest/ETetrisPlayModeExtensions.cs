using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETetrisPlayModeExtensions
{
	public static string ToEnumString(this ETetrisPlayMode value)
	{
		return value switch
		{
			ETetrisPlayMode.Normal => "Normal", 
			ETetrisPlayMode.Endless => "Endless", 
			ETetrisPlayMode.MainLine => "MainLine", 
			_ => value.ToString(), 
		};
	}

	public static ETetrisPlayMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETetrisPlayMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETetrisPlayMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETetrisPlayMode.Normal;
			return false;
		}
		switch (name)
		{
		case "Normal":
			value = ETetrisPlayMode.Normal;
			return true;
		case "Endless":
			value = ETetrisPlayMode.Endless;
			return true;
		case "MainLine":
			value = ETetrisPlayMode.MainLine;
			return true;
		default:
			value = ETetrisPlayMode.Normal;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Normal", "Endless", "MainLine" };
	}

	public static ETetrisPlayMode[] GetValues()
	{
		return new ETetrisPlayMode[3]
		{
			ETetrisPlayMode.Normal,
			ETetrisPlayMode.Endless,
			ETetrisPlayMode.MainLine
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Normal", "Endless", "MainLine" };
	}
}
