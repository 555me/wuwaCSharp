using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESpecialGamePlayConfigTypeExtensions
{
	public static string ToEnumString(this ESpecialGamePlayConfigType value)
	{
		return value switch
		{
			ESpecialGamePlayConfigType.Stalking => "Stalking", 
			ESpecialGamePlayConfigType.FreezeOnSight => "FreezeOnSight", 
			ESpecialGamePlayConfigType.FirstPersonTurret => "FirstPersonTurret", 
			ESpecialGamePlayConfigType.Eavesdrop => "Eavesdrop", 
			ESpecialGamePlayConfigType.SurfingActivity => "SurfingActivity", 
			_ => value.ToString(), 
		};
	}

	public static ESpecialGamePlayConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialGamePlayConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialGamePlayConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialGamePlayConfigType.Stalking;
			return false;
		}
		switch (name)
		{
		case "Stalking":
			value = ESpecialGamePlayConfigType.Stalking;
			return true;
		case "FreezeOnSight":
			value = ESpecialGamePlayConfigType.FreezeOnSight;
			return true;
		case "FirstPersonTurret":
			value = ESpecialGamePlayConfigType.FirstPersonTurret;
			return true;
		case "Eavesdrop":
			value = ESpecialGamePlayConfigType.Eavesdrop;
			return true;
		case "SurfingActivity":
			value = ESpecialGamePlayConfigType.SurfingActivity;
			return true;
		default:
			value = ESpecialGamePlayConfigType.Stalking;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Stalking", "FreezeOnSight", "FirstPersonTurret", "Eavesdrop", "SurfingActivity" };
	}

	public static ESpecialGamePlayConfigType[] GetValues()
	{
		return new ESpecialGamePlayConfigType[5]
		{
			ESpecialGamePlayConfigType.Stalking,
			ESpecialGamePlayConfigType.FreezeOnSight,
			ESpecialGamePlayConfigType.FirstPersonTurret,
			ESpecialGamePlayConfigType.Eavesdrop,
			ESpecialGamePlayConfigType.SurfingActivity
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Stalking", "FreezeOnSight", "FirstPersonTurret", "Eavesdrop", "SurfingActivity" };
	}
}
