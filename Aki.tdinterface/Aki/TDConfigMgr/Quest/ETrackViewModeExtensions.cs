using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETrackViewModeExtensions
{
	public static string ToEnumString(this ETrackViewMode value)
	{
		return value switch
		{
			ETrackViewMode.All => "All", 
			ETrackViewMode.Nearest => "Nearest", 
			_ => value.ToString(), 
		};
	}

	public static ETrackViewMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrackViewMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrackViewMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrackViewMode.All;
			return false;
		}
		if (!(name == "All"))
		{
			if (name == "Nearest")
			{
				value = ETrackViewMode.Nearest;
				return true;
			}
			value = ETrackViewMode.All;
			return false;
		}
		value = ETrackViewMode.All;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "All", "Nearest" };
	}

	public static ETrackViewMode[] GetValues()
	{
		return new ETrackViewMode[2]
		{
			ETrackViewMode.All,
			ETrackViewMode.Nearest
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "All", "Nearest" };
	}
}
