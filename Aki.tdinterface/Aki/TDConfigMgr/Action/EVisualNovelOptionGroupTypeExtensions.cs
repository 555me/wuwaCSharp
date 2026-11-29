using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelOptionGroupTypeExtensions
{
	public static string ToEnumString(this EVisualNovelOptionGroupType value)
	{
		return value switch
		{
			EVisualNovelOptionGroupType.Normal => "Normal", 
			EVisualNovelOptionGroupType.FullScreen => "FullScreen", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelOptionGroupType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelOptionGroupType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelOptionGroupType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelOptionGroupType.Normal;
			return false;
		}
		if (!(name == "Normal"))
		{
			if (name == "FullScreen")
			{
				value = EVisualNovelOptionGroupType.FullScreen;
				return true;
			}
			value = EVisualNovelOptionGroupType.Normal;
			return false;
		}
		value = EVisualNovelOptionGroupType.Normal;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Normal", "FullScreen" };
	}

	public static EVisualNovelOptionGroupType[] GetValues()
	{
		return new EVisualNovelOptionGroupType[2]
		{
			EVisualNovelOptionGroupType.Normal,
			EVisualNovelOptionGroupType.FullScreen
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Normal", "FullScreen" };
	}
}
