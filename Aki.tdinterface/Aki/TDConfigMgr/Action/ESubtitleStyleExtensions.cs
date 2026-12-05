using System;

namespace Aki.TDConfigMgr.Action;

public static class ESubtitleStyleExtensions
{
	public static string ToEnumString(this ESubtitleStyle value)
	{
		return value switch
		{
			ESubtitleStyle.LevelA => "LevelA", 
			ESubtitleStyle.NewLevelB => "NewLevelB", 
			_ => value.ToString(), 
		};
	}

	public static ESubtitleStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESubtitleStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESubtitleStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESubtitleStyle.LevelA;
			return false;
		}
		if (!(name == "LevelA"))
		{
			if (name == "NewLevelB")
			{
				value = ESubtitleStyle.NewLevelB;
				return true;
			}
			value = ESubtitleStyle.LevelA;
			return false;
		}
		value = ESubtitleStyle.LevelA;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "LevelA", "NewLevelB" };
	}

	public static ESubtitleStyle[] GetValues()
	{
		return new ESubtitleStyle[2]
		{
			ESubtitleStyle.LevelA,
			ESubtitleStyle.NewLevelB
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "LevelA", "NewLevelB" };
	}
}
