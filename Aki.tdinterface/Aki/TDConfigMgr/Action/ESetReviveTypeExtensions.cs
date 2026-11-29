using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetReviveTypeExtensions
{
	public static string ToEnumString(this ESetReviveType value)
	{
		return value switch
		{
			ESetReviveType.Add => "Add", 
			ESetReviveType.Remove => "Remove", 
			_ => value.ToString(), 
		};
	}

	public static ESetReviveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetReviveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetReviveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetReviveType.Add;
			return false;
		}
		if (!(name == "Add"))
		{
			if (name == "Remove")
			{
				value = ESetReviveType.Remove;
				return true;
			}
			value = ESetReviveType.Add;
			return false;
		}
		value = ESetReviveType.Add;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Add", "Remove" };
	}

	public static ESetReviveType[] GetValues()
	{
		return new ESetReviveType[2]
		{
			ESetReviveType.Add,
			ESetReviveType.Remove
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Add", "Remove" };
	}
}
