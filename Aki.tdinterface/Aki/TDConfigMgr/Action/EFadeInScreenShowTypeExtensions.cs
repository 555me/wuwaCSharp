using System;

namespace Aki.TDConfigMgr.Action;

public static class EFadeInScreenShowTypeExtensions
{
	public static string ToEnumString(this EFadeInScreenShowType value)
	{
		return value switch
		{
			EFadeInScreenShowType.White => "White", 
			EFadeInScreenShowType.Black => "Black", 
			_ => value.ToString(), 
		};
	}

	public static EFadeInScreenShowType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFadeInScreenShowType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFadeInScreenShowType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFadeInScreenShowType.White;
			return false;
		}
		if (!(name == "White"))
		{
			if (name == "Black")
			{
				value = EFadeInScreenShowType.Black;
				return true;
			}
			value = EFadeInScreenShowType.White;
			return false;
		}
		value = EFadeInScreenShowType.White;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "White", "Black" };
	}

	public static EFadeInScreenShowType[] GetValues()
	{
		return new EFadeInScreenShowType[2]
		{
			EFadeInScreenShowType.White,
			EFadeInScreenShowType.Black
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "White", "Black" };
	}
}
