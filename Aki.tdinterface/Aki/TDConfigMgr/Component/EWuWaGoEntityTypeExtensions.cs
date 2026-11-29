using System;

namespace Aki.TDConfigMgr.Component;

public static class EWuWaGoEntityTypeExtensions
{
	public static string ToEnumString(this EWuWaGoEntityType value)
	{
		return value switch
		{
			EWuWaGoEntityType.LevelCenter => "LevelCenter", 
			EWuWaGoEntityType.MovableFloor => "MovableFloor", 
			EWuWaGoEntityType.PullRod => "PullRod", 
			EWuWaGoEntityType.PressureTrigger => "PressureTrigger", 
			EWuWaGoEntityType.Gear => "Gear", 
			EWuWaGoEntityType.SpikeTrap => "SpikeTrap", 
			EWuWaGoEntityType.BowTrap => "BowTrap", 
			EWuWaGoEntityType.SaveGrid => "SaveGrid", 
			EWuWaGoEntityType.EndGrid => "EndGrid", 
			EWuWaGoEntityType.StartGrid => "StartGrid", 
			_ => value.ToString(), 
		};
	}

	public static EWuWaGoEntityType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWuWaGoEntityType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWuWaGoEntityType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWuWaGoEntityType.LevelCenter;
			return false;
		}
		switch (name)
		{
		case "LevelCenter":
			value = EWuWaGoEntityType.LevelCenter;
			return true;
		case "MovableFloor":
			value = EWuWaGoEntityType.MovableFloor;
			return true;
		case "PullRod":
			value = EWuWaGoEntityType.PullRod;
			return true;
		case "PressureTrigger":
			value = EWuWaGoEntityType.PressureTrigger;
			return true;
		case "Gear":
			value = EWuWaGoEntityType.Gear;
			return true;
		case "SpikeTrap":
			value = EWuWaGoEntityType.SpikeTrap;
			return true;
		case "BowTrap":
			value = EWuWaGoEntityType.BowTrap;
			return true;
		case "SaveGrid":
			value = EWuWaGoEntityType.SaveGrid;
			return true;
		case "EndGrid":
			value = EWuWaGoEntityType.EndGrid;
			return true;
		case "StartGrid":
			value = EWuWaGoEntityType.StartGrid;
			return true;
		default:
			value = EWuWaGoEntityType.LevelCenter;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[10] { "LevelCenter", "MovableFloor", "PullRod", "PressureTrigger", "Gear", "SpikeTrap", "BowTrap", "SaveGrid", "EndGrid", "StartGrid" };
	}

	public static EWuWaGoEntityType[] GetValues()
	{
		return new EWuWaGoEntityType[10]
		{
			EWuWaGoEntityType.LevelCenter,
			EWuWaGoEntityType.MovableFloor,
			EWuWaGoEntityType.PullRod,
			EWuWaGoEntityType.PressureTrigger,
			EWuWaGoEntityType.Gear,
			EWuWaGoEntityType.SpikeTrap,
			EWuWaGoEntityType.BowTrap,
			EWuWaGoEntityType.SaveGrid,
			EWuWaGoEntityType.EndGrid,
			EWuWaGoEntityType.StartGrid
		};
	}

	public static string[] GetNames()
	{
		return new string[10] { "LevelCenter", "MovableFloor", "PullRod", "PressureTrigger", "Gear", "SpikeTrap", "BowTrap", "SaveGrid", "EndGrid", "StartGrid" };
	}
}
