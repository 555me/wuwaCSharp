using System;

namespace Aki.TDConfigMgr.Component;

public static class ETeleCtrlTriggerTypeExtensions
{
	public static string ToEnumString(this ETeleCtrlTriggerType value)
	{
		return value switch
		{
			ETeleCtrlTriggerType.MechascoutJavelin => "MechascoutJavelin", 
			ETeleCtrlTriggerType.MechascoutExplosiveBarrel => "MechascoutExplosiveBarrel", 
			ETeleCtrlTriggerType.SpecialItemProjectile => "SpecialItemProjectile", 
			_ => value.ToString(), 
		};
	}

	public static ETeleCtrlTriggerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETeleCtrlTriggerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETeleCtrlTriggerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETeleCtrlTriggerType.MechascoutJavelin;
			return false;
		}
		switch (name)
		{
		case "MechascoutJavelin":
			value = ETeleCtrlTriggerType.MechascoutJavelin;
			return true;
		case "MechascoutExplosiveBarrel":
			value = ETeleCtrlTriggerType.MechascoutExplosiveBarrel;
			return true;
		case "SpecialItemProjectile":
			value = ETeleCtrlTriggerType.SpecialItemProjectile;
			return true;
		default:
			value = ETeleCtrlTriggerType.MechascoutJavelin;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "MechascoutJavelin", "MechascoutExplosiveBarrel", "SpecialItemProjectile" };
	}

	public static ETeleCtrlTriggerType[] GetValues()
	{
		return new ETeleCtrlTriggerType[3]
		{
			ETeleCtrlTriggerType.MechascoutJavelin,
			ETeleCtrlTriggerType.MechascoutExplosiveBarrel,
			ETeleCtrlTriggerType.SpecialItemProjectile
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "MechascoutJavelin", "MechascoutExplosiveBarrel", "SpecialItemProjectile" };
	}
}
