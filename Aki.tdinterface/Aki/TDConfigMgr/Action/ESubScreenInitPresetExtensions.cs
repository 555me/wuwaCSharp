using System;

namespace Aki.TDConfigMgr.Action;

public static class ESubScreenInitPresetExtensions
{
	public static string ToEnumString(this ESubScreenInitPreset value)
	{
		return value switch
		{
			ESubScreenInitPreset.Left => "Left", 
			ESubScreenInitPreset.Right => "Right", 
			ESubScreenInitPreset.Top => "Top", 
			ESubScreenInitPreset.Bottom => "Bottom", 
			_ => value.ToString(), 
		};
	}

	public static ESubScreenInitPreset FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESubScreenInitPreset 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESubScreenInitPreset value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESubScreenInitPreset.Left;
			return false;
		}
		switch (name)
		{
		case "Left":
			value = ESubScreenInitPreset.Left;
			return true;
		case "Right":
			value = ESubScreenInitPreset.Right;
			return true;
		case "Top":
			value = ESubScreenInitPreset.Top;
			return true;
		case "Bottom":
			value = ESubScreenInitPreset.Bottom;
			return true;
		default:
			value = ESubScreenInitPreset.Left;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Left", "Right", "Top", "Bottom" };
	}

	public static ESubScreenInitPreset[] GetValues()
	{
		return new ESubScreenInitPreset[4]
		{
			ESubScreenInitPreset.Left,
			ESubScreenInitPreset.Right,
			ESubScreenInitPreset.Top,
			ESubScreenInitPreset.Bottom
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Left", "Right", "Top", "Bottom" };
	}
}
