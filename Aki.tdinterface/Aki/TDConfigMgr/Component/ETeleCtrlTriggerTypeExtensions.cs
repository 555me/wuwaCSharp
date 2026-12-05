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
		if (!(name == "MechascoutJavelin"))
		{
			if (name == "MechascoutExplosiveBarrel")
			{
				value = ETeleCtrlTriggerType.MechascoutExplosiveBarrel;
				return true;
			}
			value = ETeleCtrlTriggerType.MechascoutJavelin;
			return false;
		}
		value = ETeleCtrlTriggerType.MechascoutJavelin;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "MechascoutJavelin", "MechascoutExplosiveBarrel" };
	}

	public static ETeleCtrlTriggerType[] GetValues()
	{
		return new ETeleCtrlTriggerType[2]
		{
			ETeleCtrlTriggerType.MechascoutJavelin,
			ETeleCtrlTriggerType.MechascoutExplosiveBarrel
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "MechascoutJavelin", "MechascoutExplosiveBarrel" };
	}
}
