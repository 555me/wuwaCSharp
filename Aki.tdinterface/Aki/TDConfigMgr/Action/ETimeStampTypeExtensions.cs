using System;

namespace Aki.TDConfigMgr.Action;

public static class ETimeStampTypeExtensions
{
	public static string ToEnumString(this ETimeStampType value)
	{
		return value switch
		{
			ETimeStampType.DungeonBegin => "DungeonBegin", 
			ETimeStampType.DungeonFinish => "DungeonFinish", 
			_ => value.ToString(), 
		};
	}

	public static ETimeStampType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETimeStampType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETimeStampType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETimeStampType.DungeonBegin;
			return false;
		}
		if (!(name == "DungeonBegin"))
		{
			if (name == "DungeonFinish")
			{
				value = ETimeStampType.DungeonFinish;
				return true;
			}
			value = ETimeStampType.DungeonBegin;
			return false;
		}
		value = ETimeStampType.DungeonBegin;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DungeonBegin", "DungeonFinish" };
	}

	public static ETimeStampType[] GetValues()
	{
		return new ETimeStampType[2]
		{
			ETimeStampType.DungeonBegin,
			ETimeStampType.DungeonFinish
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DungeonBegin", "DungeonFinish" };
	}
}
