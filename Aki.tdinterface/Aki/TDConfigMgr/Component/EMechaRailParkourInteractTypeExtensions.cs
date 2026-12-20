using System;

namespace Aki.TDConfigMgr.Component;

public static class EMechaRailParkourInteractTypeExtensions
{
	public static string ToEnumString(this EMechaRailParkourInteractType value)
	{
		return value switch
		{
			EMechaRailParkourInteractType.Swing => "Swing", 
			EMechaRailParkourInteractType.WallStunt => "WallStunt", 
			EMechaRailParkourInteractType.RailStunt => "RailStunt", 
			EMechaRailParkourInteractType.AttackDestroy => "AttackDestroy", 
			_ => value.ToString(), 
		};
	}

	public static EMechaRailParkourInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMechaRailParkourInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMechaRailParkourInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMechaRailParkourInteractType.Swing;
			return false;
		}
		switch (name)
		{
		case "Swing":
			value = EMechaRailParkourInteractType.Swing;
			return true;
		case "WallStunt":
			value = EMechaRailParkourInteractType.WallStunt;
			return true;
		case "RailStunt":
			value = EMechaRailParkourInteractType.RailStunt;
			return true;
		case "AttackDestroy":
			value = EMechaRailParkourInteractType.AttackDestroy;
			return true;
		default:
			value = EMechaRailParkourInteractType.Swing;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Swing", "WallStunt", "RailStunt", "AttackDestroy" };
	}

	public static EMechaRailParkourInteractType[] GetValues()
	{
		return new EMechaRailParkourInteractType[4]
		{
			EMechaRailParkourInteractType.Swing,
			EMechaRailParkourInteractType.WallStunt,
			EMechaRailParkourInteractType.RailStunt,
			EMechaRailParkourInteractType.AttackDestroy
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Swing", "WallStunt", "RailStunt", "AttackDestroy" };
	}
}
