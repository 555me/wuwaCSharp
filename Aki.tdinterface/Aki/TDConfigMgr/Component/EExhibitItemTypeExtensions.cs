using System;

namespace Aki.TDConfigMgr.Component;

public static class EExhibitItemTypeExtensions
{
	public static string ToEnumString(this EExhibitItemType value)
	{
		return value switch
		{
			EExhibitItemType.Phantom => "Phantom", 
			EExhibitItemType.Weapon => "Weapon", 
			_ => value.ToString(), 
		};
	}

	public static EExhibitItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExhibitItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExhibitItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExhibitItemType.Phantom;
			return false;
		}
		if (!(name == "Phantom"))
		{
			if (name == "Weapon")
			{
				value = EExhibitItemType.Weapon;
				return true;
			}
			value = EExhibitItemType.Phantom;
			return false;
		}
		value = EExhibitItemType.Phantom;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Phantom", "Weapon" };
	}

	public static EExhibitItemType[] GetValues()
	{
		return new EExhibitItemType[2]
		{
			EExhibitItemType.Phantom,
			EExhibitItemType.Weapon
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Phantom", "Weapon" };
	}
}
