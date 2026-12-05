using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetEntityTagTypeExtensions
{
	public static string ToEnumString(this ESetEntityTagType value)
	{
		return value switch
		{
			ESetEntityTagType.Add => "Add", 
			ESetEntityTagType.Remove => "Remove", 
			_ => value.ToString(), 
		};
	}

	public static ESetEntityTagType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetEntityTagType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetEntityTagType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetEntityTagType.Add;
			return false;
		}
		if (!(name == "Add"))
		{
			if (name == "Remove")
			{
				value = ESetEntityTagType.Remove;
				return true;
			}
			value = ESetEntityTagType.Add;
			return false;
		}
		value = ESetEntityTagType.Add;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Add", "Remove" };
	}

	public static ESetEntityTagType[] GetValues()
	{
		return new ESetEntityTagType[2]
		{
			ESetEntityTagType.Add,
			ESetEntityTagType.Remove
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Add", "Remove" };
	}
}
