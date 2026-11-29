using System;

namespace Aki.TDConfigMgr.Quest;

public static class EDungeonConditionTypeExtensions
{
	public static string ToEnumString(this EDungeonConditionType value)
	{
		return value switch
		{
			EDungeonConditionType.DungeonSubType => "DungeonSubType", 
			EDungeonConditionType.DungeonId => "DungeonId", 
			_ => value.ToString(), 
		};
	}

	public static EDungeonConditionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDungeonConditionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDungeonConditionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDungeonConditionType.DungeonSubType;
			return false;
		}
		if (!(name == "DungeonSubType"))
		{
			if (name == "DungeonId")
			{
				value = EDungeonConditionType.DungeonId;
				return true;
			}
			value = EDungeonConditionType.DungeonSubType;
			return false;
		}
		value = EDungeonConditionType.DungeonSubType;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DungeonSubType", "DungeonId" };
	}

	public static EDungeonConditionType[] GetValues()
	{
		return new EDungeonConditionType[2]
		{
			EDungeonConditionType.DungeonSubType,
			EDungeonConditionType.DungeonId
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DungeonSubType", "DungeonId" };
	}
}
