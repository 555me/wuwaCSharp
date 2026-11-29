using System;

namespace Aki.TDConfigMgr.Action;

public static class EDungeonEventTypeExtensions
{
	public static string ToEnumString(this EDungeonEventType value)
	{
		if (value == EDungeonEventType.RecordTimeStamp)
		{
			return "RecordTimeStamp";
		}
		return value.ToString();
	}

	public static EDungeonEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDungeonEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDungeonEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDungeonEventType.RecordTimeStamp;
			return false;
		}
		if (name == "RecordTimeStamp")
		{
			value = EDungeonEventType.RecordTimeStamp;
			return true;
		}
		value = EDungeonEventType.RecordTimeStamp;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RecordTimeStamp" };
	}

	public static EDungeonEventType[] GetValues()
	{
		return new EDungeonEventType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RecordTimeStamp" };
	}
}
