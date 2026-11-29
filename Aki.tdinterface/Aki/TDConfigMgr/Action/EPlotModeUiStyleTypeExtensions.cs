using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlotModeUiStyleTypeExtensions
{
	public static string ToEnumString(this EPlotModeUiStyleType value)
	{
		if (value == EPlotModeUiStyleType.LevelD)
		{
			return "LevelD";
		}
		return value.ToString();
	}

	public static EPlotModeUiStyleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlotModeUiStyleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlotModeUiStyleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlotModeUiStyleType.LevelD;
			return false;
		}
		if (name == "LevelD")
		{
			value = EPlotModeUiStyleType.LevelD;
			return true;
		}
		value = EPlotModeUiStyleType.LevelD;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "LevelD" };
	}

	public static EPlotModeUiStyleType[] GetValues()
	{
		return new EPlotModeUiStyleType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "LevelD" };
	}
}
