using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelBlackScreenTypeExtensions
{
	public static string ToEnumString(this EVisualNovelBlackScreenType value)
	{
		return value switch
		{
			EVisualNovelBlackScreenType.Black => "Black", 
			EVisualNovelBlackScreenType.White => "White", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelBlackScreenType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelBlackScreenType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelBlackScreenType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelBlackScreenType.Black;
			return false;
		}
		if (!(name == "Black"))
		{
			if (name == "White")
			{
				value = EVisualNovelBlackScreenType.White;
				return true;
			}
			value = EVisualNovelBlackScreenType.Black;
			return false;
		}
		value = EVisualNovelBlackScreenType.Black;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Black", "White" };
	}

	public static EVisualNovelBlackScreenType[] GetValues()
	{
		return new EVisualNovelBlackScreenType[2]
		{
			EVisualNovelBlackScreenType.Black,
			EVisualNovelBlackScreenType.White
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Black", "White" };
	}
}
