using System;

namespace Aki.TDConfigMgr.Component;

public static class ESpecialItemProjectileTypeExtensions
{
	public static string ToEnumString(this ESpecialItemProjectileType value)
	{
		if (value == ESpecialItemProjectileType.Mascot)
		{
			return "Mascot";
		}
		return value.ToString();
	}

	public static ESpecialItemProjectileType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialItemProjectileType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialItemProjectileType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialItemProjectileType.Mascot;
			return false;
		}
		if (name == "Mascot")
		{
			value = ESpecialItemProjectileType.Mascot;
			return true;
		}
		value = ESpecialItemProjectileType.Mascot;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Mascot" };
	}

	public static ESpecialItemProjectileType[] GetValues()
	{
		return new ESpecialItemProjectileType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Mascot" };
	}
}
