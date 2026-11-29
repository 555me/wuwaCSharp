using System;

namespace Aki.TDConfigMgr.Component;

public static class EElementalWellEntryTypeExtensions
{
	public static string ToEnumString(this EElementalWellEntryType value)
	{
		return value switch
		{
			EElementalWellEntryType.Entry => "Entry", 
			EElementalWellEntryType.Exit => "Exit", 
			_ => value.ToString(), 
		};
	}

	public static EElementalWellEntryType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EElementalWellEntryType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EElementalWellEntryType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EElementalWellEntryType.Entry;
			return false;
		}
		if (!(name == "Entry"))
		{
			if (name == "Exit")
			{
				value = EElementalWellEntryType.Exit;
				return true;
			}
			value = EElementalWellEntryType.Entry;
			return false;
		}
		value = EElementalWellEntryType.Entry;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Entry", "Exit" };
	}

	public static EElementalWellEntryType[] GetValues()
	{
		return new EElementalWellEntryType[2]
		{
			EElementalWellEntryType.Entry,
			EElementalWellEntryType.Exit
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Entry", "Exit" };
	}
}
