using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelTransitionTypeExtensions
{
	public static string ToEnumString(this EVisualNovelTransitionType value)
	{
		return value switch
		{
			EVisualNovelTransitionType.Location => "Location", 
			EVisualNovelTransitionType.Time => "Time", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelTransitionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelTransitionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelTransitionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelTransitionType.Location;
			return false;
		}
		if (!(name == "Location"))
		{
			if (name == "Time")
			{
				value = EVisualNovelTransitionType.Time;
				return true;
			}
			value = EVisualNovelTransitionType.Location;
			return false;
		}
		value = EVisualNovelTransitionType.Location;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Location", "Time" };
	}

	public static EVisualNovelTransitionType[] GetValues()
	{
		return new EVisualNovelTransitionType[2]
		{
			EVisualNovelTransitionType.Location,
			EVisualNovelTransitionType.Time
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Location", "Time" };
	}
}
