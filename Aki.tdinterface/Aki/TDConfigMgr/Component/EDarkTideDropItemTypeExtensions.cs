using System;

namespace Aki.TDConfigMgr.Component;

public static class EDarkTideDropItemTypeExtensions
{
	public static string ToEnumString(this EDarkTideDropItemType value)
	{
		return value switch
		{
			EDarkTideDropItemType.Item => "Item", 
			EDarkTideDropItemType.Phantom => "Phantom", 
			EDarkTideDropItemType.Weapon => "Weapon", 
			_ => value.ToString(), 
		};
	}

	public static EDarkTideDropItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDarkTideDropItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDarkTideDropItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDarkTideDropItemType.Item;
			return false;
		}
		switch (name)
		{
		case "Item":
			value = EDarkTideDropItemType.Item;
			return true;
		case "Phantom":
			value = EDarkTideDropItemType.Phantom;
			return true;
		case "Weapon":
			value = EDarkTideDropItemType.Weapon;
			return true;
		default:
			value = EDarkTideDropItemType.Item;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Item", "Phantom", "Weapon" };
	}

	public static EDarkTideDropItemType[] GetValues()
	{
		return new EDarkTideDropItemType[3]
		{
			EDarkTideDropItemType.Item,
			EDarkTideDropItemType.Phantom,
			EDarkTideDropItemType.Weapon
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Item", "Phantom", "Weapon" };
	}
}
