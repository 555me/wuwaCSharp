using System;

namespace Aki.TDConfigMgr.Action;

public static class ETrapDefensePlayerOperationTypeExtensions
{
	public static string ToEnumString(this ETrapDefensePlayerOperationType value)
	{
		return value switch
		{
			ETrapDefensePlayerOperationType.SpawnMonster => "SpawnMonster", 
			ETrapDefensePlayerOperationType.ConstructTrap => "ConstructTrap", 
			ETrapDefensePlayerOperationType.RecycleTrap => "RecycleTrap", 
			_ => value.ToString(), 
		};
	}

	public static ETrapDefensePlayerOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrapDefensePlayerOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrapDefensePlayerOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrapDefensePlayerOperationType.SpawnMonster;
			return false;
		}
		switch (name)
		{
		case "SpawnMonster":
			value = ETrapDefensePlayerOperationType.SpawnMonster;
			return true;
		case "ConstructTrap":
			value = ETrapDefensePlayerOperationType.ConstructTrap;
			return true;
		case "RecycleTrap":
			value = ETrapDefensePlayerOperationType.RecycleTrap;
			return true;
		default:
			value = ETrapDefensePlayerOperationType.SpawnMonster;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "SpawnMonster", "ConstructTrap", "RecycleTrap" };
	}

	public static ETrapDefensePlayerOperationType[] GetValues()
	{
		return new ETrapDefensePlayerOperationType[3]
		{
			ETrapDefensePlayerOperationType.SpawnMonster,
			ETrapDefensePlayerOperationType.ConstructTrap,
			ETrapDefensePlayerOperationType.RecycleTrap
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "SpawnMonster", "ConstructTrap", "RecycleTrap" };
	}
}
