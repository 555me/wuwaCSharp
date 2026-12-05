using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelBackgroundTypeExtensions
{
	public static string ToEnumString(this EVisualNovelBackgroundType value)
	{
		return value switch
		{
			EVisualNovelBackgroundType.Load => "Load", 
			EVisualNovelBackgroundType.Clean => "Clean", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelBackgroundType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelBackgroundType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelBackgroundType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelBackgroundType.Load;
			return false;
		}
		if (!(name == "Load"))
		{
			if (name == "Clean")
			{
				value = EVisualNovelBackgroundType.Clean;
				return true;
			}
			value = EVisualNovelBackgroundType.Load;
			return false;
		}
		value = EVisualNovelBackgroundType.Load;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Load", "Clean" };
	}

	public static EVisualNovelBackgroundType[] GetValues()
	{
		return new EVisualNovelBackgroundType[2]
		{
			EVisualNovelBackgroundType.Load,
			EVisualNovelBackgroundType.Clean
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Load", "Clean" };
	}
}
