using System;

namespace Aki.TDConfigMgr.Component;

public static class EElementalRangeTypeExtensions
{
	public static string ToEnumString(this EElementalRangeType value)
	{
		return value switch
		{
			EElementalRangeType.BaseShape => "BaseShape", 
			EElementalRangeType.TransportBox => "TransportBox", 
			_ => value.ToString(), 
		};
	}

	public static EElementalRangeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EElementalRangeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EElementalRangeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EElementalRangeType.BaseShape;
			return false;
		}
		if (!(name == "BaseShape"))
		{
			if (name == "TransportBox")
			{
				value = EElementalRangeType.TransportBox;
				return true;
			}
			value = EElementalRangeType.BaseShape;
			return false;
		}
		value = EElementalRangeType.BaseShape;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "BaseShape", "TransportBox" };
	}

	public static EElementalRangeType[] GetValues()
	{
		return new EElementalRangeType[2]
		{
			EElementalRangeType.BaseShape,
			EElementalRangeType.TransportBox
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "BaseShape", "TransportBox" };
	}
}
