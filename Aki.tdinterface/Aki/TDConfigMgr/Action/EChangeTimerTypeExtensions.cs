using System;

namespace Aki.TDConfigMgr.Action;

public static class EChangeTimerTypeExtensions
{
	public static string ToEnumString(this EChangeTimerType value)
	{
		return value switch
		{
			EChangeTimerType.Add => "Add", 
			EChangeTimerType.Reduce => "Reduce", 
			EChangeTimerType.Set => "Set", 
			_ => value.ToString(), 
		};
	}

	public static EChangeTimerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EChangeTimerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EChangeTimerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EChangeTimerType.Add;
			return false;
		}
		switch (name)
		{
		case "Add":
			value = EChangeTimerType.Add;
			return true;
		case "Reduce":
			value = EChangeTimerType.Reduce;
			return true;
		case "Set":
			value = EChangeTimerType.Set;
			return true;
		default:
			value = EChangeTimerType.Add;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Add", "Reduce", "Set" };
	}

	public static EChangeTimerType[] GetValues()
	{
		return new EChangeTimerType[3]
		{
			EChangeTimerType.Add,
			EChangeTimerType.Reduce,
			EChangeTimerType.Set
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Add", "Reduce", "Set" };
	}
}
