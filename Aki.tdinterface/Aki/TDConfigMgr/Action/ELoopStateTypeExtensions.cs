using System;

namespace Aki.TDConfigMgr.Action;

public static class ELoopStateTypeExtensions
{
	public static string ToEnumString(this ELoopStateType value)
	{
		return value switch
		{
			ELoopStateType.Prev => "Prev", 
			ELoopStateType.Next => "Next", 
			_ => value.ToString(), 
		};
	}

	public static ELoopStateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELoopStateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELoopStateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELoopStateType.Prev;
			return false;
		}
		if (!(name == "Prev"))
		{
			if (name == "Next")
			{
				value = ELoopStateType.Next;
				return true;
			}
			value = ELoopStateType.Prev;
			return false;
		}
		value = ELoopStateType.Prev;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Prev", "Next" };
	}

	public static ELoopStateType[] GetValues()
	{
		return new ELoopStateType[2]
		{
			ELoopStateType.Prev,
			ELoopStateType.Next
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Prev", "Next" };
	}
}
