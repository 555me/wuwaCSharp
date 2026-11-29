using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERecallDataTypeExtensions
{
	public static string ToEnumString(this ERecallDataType value)
	{
		return value switch
		{
			ERecallDataType.LevelPlay => "LevelPlay", 
			ERecallDataType.Quest => "Quest", 
			_ => value.ToString(), 
		};
	}

	public static ERecallDataType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERecallDataType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERecallDataType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERecallDataType.LevelPlay;
			return false;
		}
		if (!(name == "LevelPlay"))
		{
			if (name == "Quest")
			{
				value = ERecallDataType.Quest;
				return true;
			}
			value = ERecallDataType.LevelPlay;
			return false;
		}
		value = ERecallDataType.LevelPlay;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "LevelPlay", "Quest" };
	}

	public static ERecallDataType[] GetValues()
	{
		return new ERecallDataType[2]
		{
			ERecallDataType.LevelPlay,
			ERecallDataType.Quest
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "LevelPlay", "Quest" };
	}
}
