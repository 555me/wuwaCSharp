using System;

namespace Aki.TDConfigMgr.Component;

public static class EFillTypeExtensions
{
	public static string ToEnumString(this EFillType value)
	{
		return value switch
		{
			EFillType.Fixed => "Fixed", 
			EFillType.Direction => "Direction", 
			_ => value.ToString(), 
		};
	}

	public static EFillType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFillType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFillType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFillType.Fixed;
			return false;
		}
		if (!(name == "Fixed"))
		{
			if (name == "Direction")
			{
				value = EFillType.Direction;
				return true;
			}
			value = EFillType.Fixed;
			return false;
		}
		value = EFillType.Fixed;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Fixed", "Direction" };
	}

	public static EFillType[] GetValues()
	{
		return new EFillType[2]
		{
			EFillType.Fixed,
			EFillType.Direction
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Fixed", "Direction" };
	}
}
