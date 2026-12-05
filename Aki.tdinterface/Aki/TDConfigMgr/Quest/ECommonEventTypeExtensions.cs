using System;

namespace Aki.TDConfigMgr.Quest;

public static class ECommonEventTypeExtensions
{
	public static string ToEnumString(this ECommonEventType value)
	{
		return value switch
		{
			ECommonEventType.VarValueChange => "VarValueChange", 
			ECommonEventType.EntityStateChange => "EntityStateChange", 
			_ => value.ToString(), 
		};
	}

	public static ECommonEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECommonEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECommonEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECommonEventType.VarValueChange;
			return false;
		}
		if (!(name == "VarValueChange"))
		{
			if (name == "EntityStateChange")
			{
				value = ECommonEventType.EntityStateChange;
				return true;
			}
			value = ECommonEventType.VarValueChange;
			return false;
		}
		value = ECommonEventType.VarValueChange;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "VarValueChange", "EntityStateChange" };
	}

	public static ECommonEventType[] GetValues()
	{
		return new ECommonEventType[2]
		{
			ECommonEventType.VarValueChange,
			ECommonEventType.EntityStateChange
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "VarValueChange", "EntityStateChange" };
	}
}
